using UnityEngine;
using UnityEngine.EventSystems;

public class VRUIOperator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject ventanaInfo;

    public void OnPointerEnter(PointerEventData eventData)
    {
        ventanaInfo.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        ventanaInfo.SetActive(false);
    }
}
