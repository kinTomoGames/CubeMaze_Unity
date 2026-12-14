using Data;
using UnityEngine;
using UnityEngine.UI;

namespace ChangeCharacter
{
    public class CharacterContentView : MonoBehaviour
    {
        [SerializeField]
        private Button characterButton = default;

        [SerializeField]
        private Image characterIcon = default;

        [SerializeField]
        private GameObject selectFrame = default;

        private CharacterData characterData = null;

        private ICharacterContentVIewDelegate characterContentVIewDelegate;

        public CharacterData GetCharacterData()
        {
            return characterData;
        }

        public bool IsSelectFrame()
        {
            return selectFrame.activeSelf;
        }

        public void Init(ICharacterContentVIewDelegate eventDelegate, CharacterData data)
        {
            characterContentVIewDelegate = eventDelegate;
            characterData = data;

            characterButton.onClick.AddListener(OnClickCharacter);

            string characterIconPath = string.Format("Texture/CharacterIcon/{0}", characterData.id);

            characterIcon.sprite = Resources.Load<Sprite>(characterIconPath);

            // フレームを更新する
            UpdateSelectFrame(characterData.isUsing);
        }

        /// <summary>
        /// キャラクターを選択した場合
        /// </summary>
        private void OnClickCharacter()
        {
            if (IsSelectFrame())
            {
                // 既に選択状態の場合、何もしない
                return;
            }
            // 選択状態ではない場合、選択状態にする
            UpdateSelectFrame(true);

            // 選択状態だったキャラクターの選択状態を解除するためIDと名前を返却する
            characterContentVIewDelegate.OnClickCharacter(characterData);
        }

        /// <summary>
        /// 選択状態の更新
        /// </summary>
        /// <param name="isSelect"></param>
        public void UpdateSelectFrame(bool isSelect)
        {
            selectFrame.SetActive(isSelect);
        }
    }
}
