using UnityEngine;
using UnityEngine.EventSystems;

public class buy : MonoBehaviour
{
    
    public coin_manager coin_manager;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (coin_manager.coins > 2000)
        {
            gameObject.SetActive(false);
        }
      
    }
}
