using UnityEngine;

public class fire : MonoBehaviour
{
    public carcontroller carcontroller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("car"))
        {
            carcontroller.damage5();
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("car"))
        {
            carcontroller.damage5();
        }
    }
}
