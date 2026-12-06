
using UnityEngine;

public class coin : MonoBehaviour
{
    public coin_manager manager;
    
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
            manager.add_coin(25);
            Destroy(transform.gameObject);
            
        }
    }
   
}
