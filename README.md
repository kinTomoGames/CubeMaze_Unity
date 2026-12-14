# CubeMaze（キューブの3D迷路）

キューブを操作して迷路を抜け、ゴールまでのタイムを競うAndroid・iOS向けの3D迷路ゲームです。ステージごとに自己ベストを更新したり、オンラインランキングでほかのプレイヤーの記録に挑戦したりできます。

Unityプロジェクトは [CubeMazeGame](CubeMazeGame/) にあります。

## 公開履歴

・Android版を[Google Play ストア](https://play.google.com/store/apps/details?hl=ja&id=com.kintomo.CubeMazeGame)にリリース(削除済み)

・iOS版をApp Storeでリリース(削除済み)

## 遊び方と主な機能

1. ホームから迷路の種類とレベルを選びます。
2. カウントダウンが終わったら、前進ボタンを押し続けてキューブを動かします。曲がり角では左右のボタンで向きを変え、行き止まりでは後ろを向いて引き返します。
3. ゴールするとクリアタイムが表示されます。自己ベストと見比べ、ステージ別のランキングで順位を確認できます。

通常の迷路は赤レンガ・白レンガ・草原・空の4種類で、それぞれ8ステージあります。ビルド設定には通常の32ステージに加えて、シーズン用の1ステージが登録されています。挑戦できるステージは、クリア状況やPlayFabから取得する開催期間などによって変わります。

ほかにも、所持しているキャラクターへの切り替え、BGMの設定、お知らせの閲覧ができます。

## 技術構成

| 項目 | 内容 |
| --- | --- |
| ゲームエンジン・言語 | Unity 2022.3.62f2、C# |
| アーキテクチャ | MVP |
| アプリバージョン | 1.5.0 |
| Android | 最低APIレベル 29、ターゲットAPIレベル 34 |
| iOS | 最低対応バージョン 13.0 |
| UI・演出 | uGUI、TextMesh Pro 3.0.7、DOTween、Simple Scroll-Snap |
| カメラ | Cinemachine 2.10.3 |
| 端末内の保存 | PlayerPrefs |
| オンライン機能 | PlayFab（ログイン、進捗管理、ランキング、マスターデータ配信） |
| 分析・クラッシュレポート | Firebase Analytics、Firebase Crashlytics |
| 広告 | Google Mobile Ads（バナー広告、リワード広告） |

タイトルや迷路選択などの画面では、表示と入力を `View`、画面の進行を `Presenter`、データ処理を `Model` が担当します。
プレイ中は `InGameManager` がカウントダウンからゴールまでの状態を管理し、`Player` がキューブの移動と方向転換を処理します。

## セットアップと実行

> **クローンした状態では、コンパイルとゲームの起動に必要なファイルが不足しています。** 第三者製アセット、外部SDK、サービスの設定ファイル、署名鍵は公開対象から除外しています。除外対象の一覧は [プロジェクトの .gitignore](CubeMazeGame/.gitignore) を参照してください。

1. Unity Hubで **Unity 2022.3.62f2** をインストールします。Android向けにはAndroid Build Support（SDK・NDK・OpenJDKを含む）、iOS向けにはiOS Build Supportを追加します。
2. Git LFSを有効にしてリポジトリをクローンし、Unity Hubで `CubeMazeGame` を開きます。Unity Package Managerの依存関係は [manifest.json](CubeMazeGame/Packages/manifest.json) に記載されています。
3. PlayFab SDK、Firebase Unity SDK、Google Mobile Ads、External Dependency Manager、AdMel SDK、DOTween、Simple Scroll-Snapなどを導入します。シーンやプレハブが参照する素材、フォント、ミニマップも復元し、参照切れがないか確認します。
4. 開発用のPlayFabタイトルを用意し、クライアントにTitle IDを設定します。下記の配信データとサーバー側の処理も用意してください。
5. 対象アプリに対応するFirebase設定ファイルを配置し、広告SDKに開発用の設定を行います。Android向けにはExternal Dependency ManagerのAndroid Resolverで依存関係を解決します。
6. UnityのConsoleでコンパイルエラーがないことを確認し、[TitleScene.unity](CubeMazeGame/Assets/Scenes/UI/TitleScene.unity) を開いて再生します。ログイン後にホームから迷路を選び、ゴール後のタイムとランキングを確認します。

### PlayFabの設定

タイトル画面ではカスタムIDでログインします。迷路やキャラクターの情報は実行時に取得するため、プレイにはネットワーク接続とPlayFab側の設定が必要です。

- **タイトルデータ**に `MazeData`、`Season`、`CharacterData`、`NotificationData` を登録します。データ構造は [Assets/Scripts/Data](CubeMazeGame/Assets/Scripts/Data/) で確認できます。
- **ランキング**にはステージごとのプレイヤー統計を用意します。統計名とタイムの変換方法は [RankingApiClient.cs](CubeMazeGame/Assets/Scripts/API/RankingApiClient.cs) を参照してください。
- **CloudScript** では、アイテム付与に `grantItem`、アカウント削除に `deletePlayerAccount` を呼び出します。これらのサーバー側の実装はリポジトリに含まれていません。

### モバイル向けの設定

| 対象 | プロジェクトのアプリ識別子 | Firebase設定ファイルの配置先 |
| --- | --- | --- |
| Android | `com.kintomo.CubeMazeGame` | `Assets/Plugins/Android/google-services.json` |
| iOS | `com.kintomo.iOSCubeMazeGame` | `Assets/Firebase/GoogleService-Info.plist` |

実機で確認する場合は、UnityのBuild Settingsで対象プラットフォームに切り替えます。Androidでは署名設定を開発環境に合わせて変更し、iOSではmacOS上のXcodeで署名とビルドを行います。

## ディレクトリ構成

```text
CubeMazeGame/
├── Assets/
│   ├── Scenes/
│   │   ├── UI/             # タイトル、ホーム、迷路選択、リザルトなど
│   │   └── InGameScenes/   # 迷路の種類・レベル別のシーン
│   ├── Scripts/
│   │   ├── InGame/         # プレイヤー、カメラ、ゴール判定、ゲーム進行
│   │   ├── UI/             # 画面ごとの表示、入力、データ処理
│   │   ├── API/            # PlayFabとの通信
│   │   ├── Data/           # 迷路、シーズン、キャラクター、お知らせのデータ
│   │   └── Common/         # 端末内の保存、シーン遷移、BGMなど
│   ├── Prefabs/            # 迷路の構成パーツ、UIなど
│   └── Resources/          # プレイヤーやステージのサムネイルなど
├── Packages/               # Unityパッケージの依存関係
└── ProjectSettings/        # Unityのバージョン、ビルド対象、シーンの登録
```
