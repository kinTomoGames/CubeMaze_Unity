using UnityEngine;

namespace AnimationHander
{
    public interface IAnimationHandler
    {
        public void OnAnimationComplete();
    }

    public class AnimationHandler : MonoBehaviour
    {
        private IAnimationHandler handler;

        public void SetHandler(IAnimationHandler handler)
        {
            this.handler = handler;
        }

        /// <summary>
        /// アニメーション終了時のイベントコールバック
        /// </summary>
        public void OnAnimationComplete()
        {
            if (handler == null)
            {
                return;
            }
            handler.OnAnimationComplete();
        }
    }
}
