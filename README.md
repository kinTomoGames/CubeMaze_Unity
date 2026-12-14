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
| テスト | Unity Test Framework 1.1.33、NUnit（EditMode） |

## アーキテクチャ

タイトル、ホーム、迷路選択、リザルト、ランキング、キャラクター変更、メニュー、共通ヘッダーの8か所でMVPを採用しています。

| 役割 | 担当する処理 |
| --- | --- |
| View | ボタン入力をインターフェース経由でPresenterに通知し、UIやキャラクターを表示します。 |
| Presenter | Modelを生成し、画面の初期化、処理結果に応じた表示指示、シーン遷移を管理します。 |
| Model | ゲームルールの判定、データの取得・保存、シーン間のデータ受け渡しを担当します。8か所とも通常のC#クラスです。 |

ローディングやエラー表示は [ScreenView.cs](CubeMazeGame/Assets/Scripts/UI/Common/ScreenView.cs) の基底クラスに、プレイヤーの生成は [CharacterFactory.cs](CubeMazeGame/Assets/Scripts/UI/Common/CharacterFactory.cs) にまとめています。

### プレイ開始からリザルトまで

1. 迷路選択時に [MazeRules](CubeMazeGame/Assets/Scripts/Data/MazeData/MazeRules.cs) がステージの解放条件とシーズンの開催期間を判定します。開催中のシーズンに挑戦する場合は、[SeasonStaminaService](CubeMazeGame/Assets/Scripts/UI/Header/SeasonStamina/SeasonStaminaService.cs) がサーバーの残量と日付から、スタミナの消費やリワード広告の要否を判定します。
2. プレイ中は `InGameManager` が進行を管理し、`Player` が移動と方向転換を処理します。ゴール時のタイムは分・秒・100分の1秒を保持する `ClearTime` として、`InGameDataTransfer` 経由でリザルト画面に渡します。
3. リザルト画面では自己ベストと比較してランキングを更新します。[ExperienceCalculator](CubeMazeGame/Assets/Scripts/Data/ExperienceCalculator.cs) がレベルアップと余剰経験値を計算し、[ClearResult](CubeMazeGame/Assets/Scripts/Data/ClearResult.cs) が経験値・レベル・迷路の進捗をまとめます。PlayFabへの保存に成功すると、端末内のデータにも反映します。

## セットアップと実行

> **クローンした状態では、コンパイルとゲームの起動に必要なファイルが不足しています。** 第三者製アセット、外部SDK、サービスの設定ファイル、署名鍵は公開対象から除外しています。除外対象の一覧は [プロジェクトの .gitignore](CubeMazeGame/.gitignore) を参照してください。

1. Unity Hubで **Unity 2022.3.62f2** をインストールします。Android向けにはAndroid Build Support（SDK・NDK・OpenJDKを含む）、iOS向けにはiOS Build Supportを追加します。
2. Git LFSを有効にしてリポジトリをクローンし、Unity Hubで `CubeMazeGame` を開きます。Unity Package Managerの依存関係は [manifest.json](CubeMazeGame/Packages/manifest.json) に記載されています。
3. PlayFab SDK、Firebase Unity SDK、Google Mobile Ads、External Dependency Manager、AdMel SDK、DOTween、Simple Scroll-Snapなどを導入します。シーンやプレハブが参照する素材、フォント、ミニマップも復元し、参照切れがないか確認します。
4. 開発用のPlayFabタイトルを用意し、[TitleLoginService.cs](CubeMazeGame/Assets/Scripts/UI/Title/TitleLoginService.cs) で `Debug.isDebugBuild` に応じて切り替えるTitle IDを自分の環境に合わせます。下記の配信データとサーバー側の処理も用意してください。
5. 対象アプリに対応するFirebase設定ファイルを配置し、広告SDKに開発用の設定を行います。Android向けにはExternal Dependency ManagerのAndroid Resolverで依存関係を解決します。
6. UnityのConsoleでコンパイルエラーがないことを確認し、[TitleScene.unity](CubeMazeGame/Assets/Scenes/UI/TitleScene.unity) を開いて再生します。ログイン後にホームから迷路を選び、ゴール後のタイムとランキングを確認します。

### PlayFabの設定

タイトル画面ではカスタムIDでログインします。迷路やキャラクターの情報は実行時に取得するため、プレイにはネットワーク接続とPlayFab側の設定が必要です。

- **タイトルデータ**に `MazeData`、`Season`、`CharacterData`、`NotificationData` を登録します。データ構造は [Assets/Scripts/Data](CubeMazeGame/Assets/Scripts/Data/) で確認できます。迷路一覧の取得には、サーバー時刻を日本時間に換算したときに開催中となるシーズンが必要です。開始日と終了日はどちらも当日の午前0時を境界とし、その時刻を含みます。
- **経験値マスター**はタイトルデータの `LevelMasterData` に登録します。各レベルの `level` と必要経験値 `max_exp` の定義は [MasterDataManager.cs](CubeMazeGame/Assets/Scripts/Common/MasterData/MasterDataManager.cs) を参照してください。
- **ランキング**にはステージごとのプレイヤー統計を用意します。統計名は [RankingApiClient.cs](CubeMazeGame/Assets/Scripts/API/RankingApiClient.cs)、タイムとスコアの変換は [ClearTime.cs](CubeMazeGame/Assets/Scripts/Data/ClearTime.cs) で定義しています。例えば `2:59.99` は `-25999` として保存し、短いタイムほどスコアが高くなります。
- **CloudScript** では、アイテム付与に `grantItem`、アカウント削除に `deletePlayerAccount` を呼び出します。これらのサーバー側の実装はリポジトリに含まれていません。

### モバイル向けの設定

| 対象 | プロジェクトのアプリ識別子 | Firebase設定ファイルの配置先 |
| --- | --- | --- |
| Android | `com.kintomo.CubeMazeGame` | `Assets/Plugins/Android/google-services.json` |
| iOS | `com.kintomo.iOSCubeMazeGame` | `Assets/Firebase/GoogleService-Info.plist` |

実機で確認する場合は、UnityのBuild Settingsで対象プラットフォームに切り替えます。Androidでは署名設定を開発環境に合わせて変更し、iOSではmacOS上のXcodeで署名とビルドを行います。

## テストの実行

外部SDKとアセットを復元し、コンパイルエラーを解消してから、Unityの **Window → General → Test Runner** を開きます。**EditMode** タブで以下のテストクラスを選び、**Run Selected** を実行します。

| テストクラス | 件数 | 確認内容 |
| --- | ---: | --- |
| [GameRulesTests](CubeMazeGame/Assets/Tests/Editor/GameRulesTests.cs) | 23 | 100分以上のタイム、スコア変換、経験値、初回・再クリア、迷路の解放条件、開催期間、保存日時やJSONの読み込み |
| [SeasonStaminaTests](CubeMazeGame/Assets/Tests/Editor/SeasonStaminaTests.cs) | 9 | 過去シーズンの参加、サーバー残量の優先、日付変更時の回復、広告の要否、通信・保存失敗時の処理 |
| [ScreenBindingTests](CubeMazeGame/Assets/Tests/Editor/ScreenBindingTests.cs) | 7 | UIの7シーンを開き、PresenterとViewの参照やMissing Scriptを検査 |

計39件のテストはPlayFabに接続せずに実行できます。スタミナのテストでは `ISeasonStaminaStore` を実装したテスト用のストアで、サーバー時刻や残量、通信失敗を再現します。

## ディレクトリ構成

```text
CubeMazeGame/
├── Assets/
│   ├── Scenes/
│   │   ├── UI/             # タイトル、ホーム、迷路選択、リザルトなど
│   │   └── InGameScenes/   # 迷路の種類・レベル別のシーン
│   ├── Scripts/
│   │   ├── InGame/         # プレイヤー、カメラ、ゴール判定、ゲーム進行
│   │   ├── UI/             # 画面ごとのModel・View・Presenter
│   │   │   ├── Common/     # 共通View、キャラクター生成
│   │   │   └── Header/SeasonStamina/  # スタミナの表示、判定、同期
│   │   ├── API/            # PlayFabとの通信、タイトルデータのJSON変換
│   │   ├── Data/           # クリアタイム、経験値計算、迷路のルールと各種データ
│   │   └── Common/         # 端末内の保存、マスターデータ、シーン遷移、BGM
│   ├── Tests/Editor/       # EditModeテスト
│   ├── Prefabs/            # 迷路の構成パーツ、UIなど
│   └── Resources/          # プレイヤーやステージのサムネイルなど
├── Packages/               # Unityパッケージの依存関係
└── ProjectSettings/        # Unityのバージョン、ビルド対象、シーンの登録
```
