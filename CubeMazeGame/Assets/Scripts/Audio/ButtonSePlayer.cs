using UnityEngine;
using UnityEngine.UI;

namespace AudioPlayer
{
    public class ButtonSePlayer : MonoBehaviour
    {
        [SerializeField]
        private AudioSource seAudioScource = default;

        [SerializeField]
        private AudioClip seAudioClip = default;

        [SerializeField]
        private Button button = default;

        public void Start()
        {
            button.onClick.AddListener(OnPlayButtonSe);
        }

        /// <summary>
        /// ボタンSEを再生
        /// </summary>
        public void OnPlayButtonSe()
        {
            // ボタンSEを再生
            seAudioScource.PlayOneShot(seAudioClip);
        }
    }
}
