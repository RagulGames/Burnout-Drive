using UnityEngine;

public class dam_rock : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public carcontroller carcontroller;
    public ParticleSystem spark;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("car"))
        {
            carcontroller.damage2();
            ContactPoint contactPoint = collision.contacts[0];
            spark.transform.position = contactPoint.point;
            spark.Play();
            
        }
        
    }
}
