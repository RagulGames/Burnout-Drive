
using UnityEngine;
using UnityEngine.EventSystems;

public class mouse_click : MonoBehaviour,
IPointerClickHandler
{
  public void OnPointerClick(PointerEventData eventData)
    {
        gameObject.SetActive(false);
    }
}
