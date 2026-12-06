using UnityEngine;

public class wall_rock : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public carcontroller carcontroller;
    public ParticleSystem spark;
    public GameObject prefab;
    public GameObject sphere;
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
            carcontroller.damage();
            ContactPoint contactPoint = collision.contacts[0];
            spark.transform.position = contactPoint.point;
            spark.Play();
        }
      
    }
}
