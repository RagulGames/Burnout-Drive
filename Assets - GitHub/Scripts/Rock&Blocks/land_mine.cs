using UnityEngine;

public class land_mine : MonoBehaviour
{
    public GameObject explostion;
    public GameObject landmine;
    public GameObject light0;
    public carcontroller carcontroller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        explostion.SetActive(false);
        landmine.SetActive(true);
        light0.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("car"))
        {
            explostion.SetActive(true);
            landmine.SetActive(false);
            light0.SetActive(false);
            carcontroller.damage4();
        }
       
    }
}
