using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

// 1行目はテーマ名。以降は南から北、左から右に1マス1桁の16進数で壁を記録。
// 北=1、東=2、南=4、西=8。描画と当たり判定を同じデータからインポートする。
[ScriptedImporter(1, "mazelayout")]
public sealed class MazeLayoutImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext context)
    {
        var lines = File.ReadAllLines(context.assetPath);
        var theme = lines[0];
        int size = lines.Length - 1;
        var grid = lines.Skip(1).Select(row => row.Select(c => Convert.ToInt32(c.ToString(), 16)).ToArray()).ToArray();
        if (size < 2 || grid.Any(row => row.Length != size))
            throw new InvalidDataException("迷路は正方形で指定してください。");

        bool relay = theme == "AsterRelay";
        string folder = "Assets/Prefabs/Stage/" + (relay ? "" : "Frontiers/") + theme + "/";
        T Load<T>(string file) where T : UnityEngine.Object
        {
            context.DependsOnArtifact(folder + file);
            return AssetDatabase.LoadAssetAtPath<T>(folder + file);
        }

        var material = Load<Material>(relay ? "Aurora.mat" : "Atmosphere.mat");
        var root = new GameObject("Layout");
        GameObject Part(string label)
        {
            var part = new GameObject(label);
            part.transform.SetParent(root.transform, false);
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return part;
        }

        float width = size * 4;
        var deck = new Batch(Part("Deck"));
        var walls = new Batch(Part("Ramparts"));
        var pillars = new Batch(Part("Pillars"));
        var wall = new Module(Load<Mesh>(relay ? "02 Bulkheads.asset" : "Walls.asset"));
        var post = new Module(Load<Mesh>(relay ? "03 Connectors.asset" : "Pillars.asset"));
        var wallSize = new Vector3(4, relay ? 4 : 2.5f, .4f);
        var postSize = relay ? new Vector3(.8f, 4.4f, .8f) : new Vector3(.62f, 2.8f, .62f);
        deck.Box(new Vector3(width / 2, -.25f, width / 2), new Vector3(width, .5f, width));

        for (int z = 0; z <= size; z++)
        for (int x = 0; x <= size; x++)
        {
            var p = new Vector3(x * 4, 0, z * 4);
            pillars.Append(post, 0, p);
            pillars.Box(p + Vector3.up * (relay ? 2 : 1.4f), postSize);
            if (x == size || z == size) continue;

            int bits = grid[z][x];
            if ((z == 0 && (bits & 4) == 0) || (x == 0 && (bits & 8) == 0) ||
                ((bits & 1) != 0) != (z == size - 1 || (grid[z + 1][x] & 4) != 0) ||
                ((bits & 2) != 0) != (x == size - 1 || (grid[z][x + 1] & 8) != 0))
                throw new InvalidDataException($"壁の不一致 ({x}, {z})");

            deck.Tile(p, bits, relay, width - 2);
            if ((bits & 1) != 0) Wall(p + new Vector3(2, 0, 4), true);
            if ((bits & 2) != 0) Wall(p + new Vector3(4, 0, 2), false);
            if (x == 0) Wall(p + Vector3.forward * 2, false);
            if (z == 0) Wall(p + Vector3.right * 2, true);
        }
        void Wall(Vector3 center, bool horizontal)
        {
            walls.Append(wall, horizontal ? 1 : 0, center, width - 2);
            walls.Box(center + Vector3.up * wallSize.y / 2,
                horizontal ? wallSize : new Vector3(wallSize.z, wallSize.y, wallSize.x));
        }

        deck.Save(context);
        walls.Save(context);
        pillars.Save(context);
        context.AddObjectToAsset("Layout", root);
        context.SetMainObject(root);
    }

    // Lv.1の結合メッシュは各81部品。壁の先頭2枚は縦・横、柱の先頭は原点。
    private sealed class Module
    {
        public readonly Vector3[] positions, normals;
        public readonly Vector2[] uv;
        public readonly Color32[] colors;
        public readonly int[] triangles;
        public readonly int vertices, indices;

        public Module(Mesh mesh)
        {
            positions = mesh.vertices;
            normals = mesh.normals;
            uv = mesh.uv;
            colors = mesh.colors32;
            triangles = mesh.triangles;
            vertices = positions.Length / 81;
            indices = triangles.Length / 81;
            if (positions.Length % 81 != 0 || triangles.Length % 81 != 0)
                throw new InvalidDataException(mesh.name);
        }
    }

    private sealed class Batch
    {
        private readonly GameObject part;
        private readonly List<Vector3> positions = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Vector2> uv = new List<Vector2>();
        private readonly List<Vector4> edges = new List<Vector4>();
        private readonly List<Color32> colors = new List<Color32>();
        private readonly List<int> triangles = new List<int>();

        public Batch(GameObject part) => this.part = part;

        public void Box(Vector3 center, Vector3 size)
        {
            var box = part.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        public void Append(Module source, int index, Vector3 center, float goal = 0)
        {
            int start = source.vertices * index;
            int offset = positions.Count - start;
            if (goal > 0) center -= index == 0 ? new Vector3(4, 0, 2) : new Vector3(2, 0, 0);
            for (int i = start; i < start + source.vertices; i++)
            {
                positions.Add(source.positions[i] + center);
                normals.Add(source.normals[i]);
                colors.Add(source.colors[i]);
                uv.Add(new Vector2(source.uv[i].x, goal));
            }
            for (int i = 0; i < source.indices; i++)
                triangles.Add(offset + source.triangles[index * source.indices + i]);
        }

        public void Tile(Vector3 p, int mask, bool relay, float goal)
        {
            int first = positions.Count;
            positions.Add(p);
            positions.Add(p + Vector3.forward * 4);
            positions.Add(p + new Vector3(4, 0, 4));
            positions.Add(p + Vector3.right * 4);
            for (int i = 0; i < 4; i++)
            {
                normals.Add(Vector3.up);
                colors.Add(Color.white);
                uv.Add(new Vector2(relay ? 4 : 3, goal));
                if (relay) edges.Add(new Vector4(mask & 1, mask >> 1 & 1, mask >> 2 & 1, mask >> 3 & 1));
            }
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }

        public void Save(AssetImportContext context)
        {
            var mesh = new Mesh { name = part.name };
            if (positions.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(positions);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetUVs(0, uv);
            if (edges.Count > 0) mesh.SetUVs(1, edges);
            mesh.SetTriangles(triangles, 0);
            context.AddObjectToAsset(part.name, mesh);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
        }
    }
}
