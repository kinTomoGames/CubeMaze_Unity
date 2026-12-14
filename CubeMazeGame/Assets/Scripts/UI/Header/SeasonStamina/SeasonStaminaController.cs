using System;
using System.Collections.Generic;
using API;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace SeasonStamina
{
    public interface ISeasonStaminaController
    {
        public void OnCompleteUpdatingSeasonStamina(bool isSuccess);
    }

    public class SeasonStaminaController : MonoBehaviour
    {
        [SerializeField]
        private GameObject stamina1;

        [SerializeField]
        private GameObject stamina2;

        [SerializeField]
        private GameObject stamina3;

        public static int SEASON_STAMINA_MAX_COUNT = 3;

        private ISeasonStaminaController seasonStaminaControllerDelegate;

        private Action<bool, bool> callback = null;

        void Start()
        {
            var stamina = InternalData.GetNowSeasonStamina();

            // シーズンスタミナ画像を更新
            UpdateSeasonStaminaImage(stamina);
        }

        public void SetDelegate(ISeasonStaminaController seasonStaminaControllerDelegate)
        {
            this.seasonStaminaControllerDelegate = seasonStaminaControllerDelegate;

            // シーズンスタミナを更新する
            UpdateSeasonStamina();
        }

        /// <summary>
        /// シーズンスタミナ画像の更新
        /// </summary>
        /// <param name="stamina"></param>
        private void UpdateSeasonStaminaImage(int stamina)
        {
            switch (stamina)
            {
                case 1:
                    stamina1.SetActive(true);
                    stamina2.SetActive(false);
                    stamina3.SetActive(false);
                    break;
                case 2:
                    stamina1.SetActive(true);
                    stamina2.SetActive(true);
                    stamina3.SetActive(false);
                    break;
                case 3:
                    stamina1.SetActive(true);
                    stamina2.SetActive(true);
                    stamina3.SetActive(true);
                    break;
                default:
                    stamina1.SetActive(false);
                    stamina2.SetActive(false);
                    stamina3.SetActive(false);
                    break;
            }
        }

        /// <summary>
        /// シーズンスタミナを更新する
        /// </summary>
        public void UpdateSeasonStamina(Action<bool, bool> callback = null)
        {
            if (callback != null)
            {
                this.callback = callback;
            }
            // 現在のサーバー時間を取得する
            ServerTimeApi.GetServerNowTime((isSuccess, nowTime, beforeTime) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ReturnData(false, false);
                    return;
                }

                if (beforeTime == null)
                {
                    // 時間が保存されていない場合
                    ReturnData(true, false);
                    return;
                }

                if (nowTime.Date > beforeTime.Value.Date)
                {
                    // 日時が変更されている場合、シーズンスタミナを上限まで回復させる
                    UpdateMaxSeasonStamina();
                    return;
                }

                // 日時が変更されていない場合
                ReturnData(true, false);
            });
        }

        /// <summary>
        /// シーズンスタミナを最大まで更新する
        /// </summary>
        private void UpdateMaxSeasonStamina()
        {
            // 現在のシーズンスタミナを取得する
            SeasonApi.GetSeasonStamina((isSuccess, season) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ReturnData(false, false);
                    return;
                }
                // 成功時

                if (season < SEASON_STAMINA_MAX_COUNT)
                {
                    // シーズンスタミナが最大値より少ない場合、最大値まで回復する
                    SaveMaxSeasonStamina();
                }
                else
                {
                    // 既にシーズンスタミナが最大値の場合
                    ReturnData(true, false);
                }
            });
        }

        /// <summary>
        /// シーズンスタミナを最大まで回復させる
        /// </summary>
        private void SaveMaxSeasonStamina()
        {
            // シーズンスタミナを最大まで回復させる
            SeasonApi.SaveSeasonStamina(SEASON_STAMINA_MAX_COUNT, isSuccess =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ReturnData(false, false);
                    return;
                }
                // 成功時
                // シーズンスタミナ画像の更新
                UpdateSeasonStaminaImage(SEASON_STAMINA_MAX_COUNT);

                // スタミナを保存しておく
                InternalData.SaveNowSeasonStamina(SEASON_STAMINA_MAX_COUNT);

                Debug.Log("Success SaveMaxSeasonStamina");

                ReturnData(true, true);
            });
        }

        /// <summary>
        /// データ返却用メソッド
        /// </summary>
        /// <param name="isSuccess">成功したかどうか</param>
        /// <param name="isUpdatingMaxSeasonStamina">Maxまでスタミナを回復したかどうか</param>
        private void ReturnData(bool isSuccess, bool isUpdatingMaxSeasonStamina)
        {
            if (callback == null)
            {
                seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(isSuccess);
            }
            else
            {
                callback.Invoke(isSuccess, isUpdatingMaxSeasonStamina);
                callback = null;
            }
        }
    }
}
