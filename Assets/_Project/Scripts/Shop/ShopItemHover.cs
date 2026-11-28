using UnityEngine;
using UnityEngine.EventSystems;

public class ShopItemHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("UI References")]
    [SerializeField] private GameObject popUpPanel;

    private void OnEnable()
    {
        HidePopUp();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowPopUp();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HidePopUp();
    }

    private void ShowPopUp()
    {
        if (popUpPanel != null)
        {
            popUpPanel.SetActive(true);
        }
    }

    private void HidePopUp()
    {
        if (popUpPanel != null)
        {
            popUpPanel.SetActive(false);
        }
    }

    private void OnDisable()
    {
        HidePopUp();
    }
}