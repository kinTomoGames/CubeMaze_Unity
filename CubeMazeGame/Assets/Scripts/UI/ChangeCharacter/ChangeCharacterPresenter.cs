using System.Collections.Generic;
using AnimationHander;
using API;
using Data;
using Error;
using GoogleMobileAds.Api;
using Header;
using UnityEngine;
using UnityEngine.UI;

namespace ChangeCharacter
{
    // ChangeCharacterViewからChangeCharacterPresenterに依頼する処理のインターフェース
    public interface IChangeCharacterEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public interface ICharacterContentVIewDelegate
    {
        public void OnClickCharacter(CharacterData characterData);
    }

    public abstract class ChangeCharacterPresenterView : MonoBehaviour
    {
        // ChangeCharacterViewの初期化用抽象メソッド
        public abstract void Init();
        // ChangeCharacterViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IChangeCharacterEventDelegate eventDelegate);
    }

    public class ChangeCharacterPresenter : MonoBehaviour, IChangeCharacterEventDelegate, IAnimationHandler, IHeaderProcessDelegate, ICharacterContentVIewDelegate, IErrorDialog
    {
        [SerializeField]
        private ChangeCharacterView view = default;

        [SerializeField]
        private ChangeCharacterModel model = default;

        [SerializeField]
        private Transform characterScrollContentTransform = default;

        [SerializeField]
        private GameObject characterContentViewObject = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private HeaderPresenter headerPresenter = default;

        [SerializeField]
        private Button selectOkButton = default;

        [SerializeField]
        private AdmobUnitBanner banner = default;

        [SerializeField]
        private GameObject errorDialogBackground = default;

        [SerializeField]
        private ErrorDialog errorDialog = default;

        private GameObject useCharacter = default;

        private List<CharacterContentView> characterContentViewList = default;

        // 保存している現在使用中のキャラクター名
        private string saveUseCharacterName = null;

        private CharacterData selectingCharacterData = null;

        void Start()
        {
            errorDialogBackground.SetActive(false);
            // ロード画面の表示
            loadingView.SetActive(true);

            // HomeViewの初期化
            view.Init();
            // HomeViewにインターフェースを渡す
            view.SetEventDelegate(this);
            // HeaderPresenterにインターフェースを渡す
            headerPresenter.SetHeaderProcessDelegate(this);

            overViewAnimationHander.SetHandler(this);

            // 使用しているキャラクターを取得する
            saveUseCharacterName = InternalData.GetUseCharacterName();
            // 使用しているキャラクターを生成する
            useCharacter = model.InstantiateUseCharacter(saveUseCharacterName);

            // OverView中は使用キャラクターを隠す
            useCharacter.SetActive(false);

            // 選択OKボタンの押下コールバック設定
            selectOkButton.onClick.AddListener(OnClickSelectOkButton);
            // 最初は変更ないのでボタンを非活性化
            selectOkButton.interactable = false;

            // キャラクターリストを表示する処理プロセス
            ShowCharacterListProcess();
        }

        /// <summary>
        /// キャラクターリストを表示する処理プロセス
        /// </summary>
        private void ShowCharacterListProcess()
        {
            // リストを初期化しておく
            characterContentViewList = new List<CharacterContentView>();

            // キャラクターリストを取得する
            model.GetCharacterDataList((isSuccess, characterDataList) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // 成功時
                foreach (var characterData in characterDataList)
                {
                    // スクロールのコンテンツを追加する
                    AddScrollContentView(characterData);
                }

                // ロード画面を終了する
                FinishLoadingView();
            });
        }

        /// <summary>
        /// コンテンツの追加処理
        /// </summary>
        private void AddScrollContentView(CharacterData characterData)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(characterContentViewObject, characterScrollContentTransform);

            // アイテムの名前を設定 (UIの場合はテキストなどの変更)
            var characterContentView = content.GetComponentInChildren<CharacterContentView>();
            if (characterContentView != null)
            {
                // コンテンツを初期化
                characterContentView.Init(this, characterData);

                // リストに追加しておく
                characterContentViewList.Add(characterContentView);
            }
        }

        /// <summary>
        /// ロード画面の終了処理
        /// </summary>
        private void FinishLoadingView()
        {
            // overViewのアニメーション開始
            overView.SetActive(true);

            // ロード画面の非表示
            loadingView.SetActive(false);
        }

        public void LoadScene(string sceneName)
        {
            // 広告バナーの破棄
            banner.DestroyBanner();

            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            // 広告バナーの表示
            banner.ShowBanner(AdPosition.BottomLeft);

            // 使用キャラクターを表示させる
            useCharacter.SetActive(true);
        }

        /// <summary>
        /// Headerプロセスが完了した時のコールバック
        /// </summary>
        /// <param name="isSuccess"></param>
        public void OnCompleteHeaderProcessInitialize(bool isSuccess)
        {
            if (!isSuccess)
            {
                // エラー時
                ShowErrorDialog();
                return;
            }
            // ロード画面を終了する
            FinishLoadingView();
        }

        /// <summary>
        /// キャラクターを選択した場合のコールバック
        /// </summary>
        /// <param name="characterData">選択したキャラクターデータ</param>
        public void OnClickCharacter(CharacterData characterData)
        {
            var characterId = characterData.id;
            var characterName = characterData.name;

            foreach (var contentView in characterContentViewList)
            {
                if (!contentView.IsSelectFrame())
                {
                    // 選択状態ではない場合、何もしない
                    return;
                }
                if (contentView.GetCharacterData().id != characterId)
                {
                    // 選択したキャラクター以外の場合、選択状態を解除する
                    contentView.UpdateSelectFrame(false);
                }
            }

            // 3Dオブジェクトを更新する
            UpdateUseCharacter3DObject(characterName);

            // データを格納
            selectingCharacterData = characterData;

            // 保存している使用キャラクターと同じキャラクターの場合、OKボタンを非活性にする
            selectOkButton.interactable = saveUseCharacterName != characterName;
        }

        /// <summary>
        /// 使用キャラクターの3Dオブジェクトを更新する
        /// </summary>
        private void UpdateUseCharacter3DObject(string characterName)
        {
            // 一旦現在の使用キャラクターオブジェクトを削除する
            Destroy(useCharacter);

            // 選択したキャラクターを生成する
            useCharacter = model.InstantiateUseCharacter(characterName);
            // 選択したキャラクターを表示する
            useCharacter.gameObject.SetActive(true);
        }

        /// <summary>
        /// 選択OKボタン押下時
        /// </summary>
        private void OnClickSelectOkButton()
        {
            // 一旦3Dキャラを非表示
            useCharacter.gameObject.SetActive(false);

            // ロード画面の表示
            loadingView.SetActive(true);

            var updateCharacterName = selectingCharacterData.name;

            // 使用キャラクター保存処理
            CharacterApi.UpdateUseCharacterName(updateCharacterName, isSuccess =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // 成功時
                // 内部データでも保存しておく
                InternalData.SaveUseCharacterName(updateCharacterName);

                saveUseCharacterName = updateCharacterName;

                // ロード画面の非表示
                loadingView.SetActive(false);

                // 3Dキャラを表示
                useCharacter.gameObject.SetActive(true);
            });
        }

        /// <summary>
        /// エラーダイアログ表示
        /// </summary>
        private void ShowErrorDialog()
        {
            if (errorDialogBackground.activeSelf)
            {
                // 既に表示している場合は何もしない
                return;
            }
            errorDialog.Init(this);
            errorDialogBackground.SetActive(true);
        }

        /// <summary>
        /// エラーダイアログのボタンクリックハンドリング
        /// </summary>
        public void OnClickErrorDialogButton()
        {
            // 再起動
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
