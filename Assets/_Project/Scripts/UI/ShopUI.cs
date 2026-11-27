
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [Header("Panel References")]
    [SerializeField] private GameObject hubPanel;

    [SerializeField] private GameObject shopPanel;

    private void Start()
    {
        CloseShop();
    }

    public void OpenShop()
    {
        hubPanel.SetActive(false);

        shopPanel.SetActive(true);
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);

        hubPanel.SetActive(true);
    }
}
