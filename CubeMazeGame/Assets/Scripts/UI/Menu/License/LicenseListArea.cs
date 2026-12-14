using UnityEngine;

public class LicenseListArea : MonoBehaviour
{
    [SerializeField]
    private GameObject licenseScrollView = default;

    public void Init()
    {
        licenseScrollView.SetActive(true);
    }
}
