using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public interface IBgmSettingArea
    {
        public void OnValueChangedBgmPlayToggle(bool isPlayBgm);
    }

    public class BgmSettingArea : MonoBehaviour
    {
        [SerializeField]
        private Toggle bgmPlaySettingToggle = default;

        private IBgmSettingArea bgmSettingAreaDelegate;

        public void Init(IBgmSettingArea bgmSettingArea, bool isPlayBgm)
        {
            bgmSettingAreaDelegate = bgmSettingArea;
            bgmPlaySettingToggle.isOn = isPlayBgm;

            bgmPlaySettingToggle.onValueChanged.AddListener(OnValueChangedToggle);
        }

        /// <summary>
        /// トグル状態監視
        /// </summary>
        /// <param name="isOn"></param>
        private void OnValueChangedToggle(bool isOn)
        {
            bgmPlaySettingToggle.isOn = isOn;

            if (isOn)
            {
                // 再生開始
                BgmManager.Instance.PlayOutGameBgm(true);
            }
            else
            {
                // 再生停止
                BgmManager.Instance.StopPlayingBgm();
            }

            bgmSettingAreaDelegate.OnValueChangedBgmPlayToggle(isOn);
        }
    }
}
