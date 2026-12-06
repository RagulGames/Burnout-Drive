using UnityEngine;
using UnityEngine.EventSystems;

public class col_sphere : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public coin_manager coin_manager;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (coin_manager.coins > 2500)
        {
            gameObject.SetActive(false);
        }
    }
}