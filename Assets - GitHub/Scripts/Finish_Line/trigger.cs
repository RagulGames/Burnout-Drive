using UnityEngine;

public class trigger : MonoBehaviour
{
    public GameObject ene_car;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         ene_car.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "car")
        {
            ene_car.SetActive(true);
        }
    }
}
