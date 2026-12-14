using UnityEngine;

namespace SeasonStamina
{
    public class SeasonStaminaController : MonoBehaviour
    {
        [SerializeField] private GameObject stamina1;
        [SerializeField] private GameObject stamina2;
        [SerializeField] private GameObject stamina3;

        public void Display(int count)
        {
            stamina1.SetActive(count >= 1);
            stamina2.SetActive(count >= 2);
            stamina3.SetActive(count >= 3);
        }
    }
}
