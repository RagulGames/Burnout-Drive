
using UnityEngine;


public class enemy_move : MonoBehaviour
{

    public Transform player;
    public carcontroller carcontroller;
    private float speed;
    public float distance1;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        speed = (carcontroller.enemy_speed / 1.5f) + 7.5f;
        Vector3 direction = (player.transform.position - transform.transform.position).normalized;
        Quaternion targetrot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetrot, 10 * Time.deltaTime);
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        Vector3 distance = carcontroller.transform.position - transform.transform.position;
        distance1 = distance.magnitude;
        if (distance1 < 2)
        {
            carcontroller.damage3();
            carcontroller.StartCoroutine(carcontroller.death());

        }

    }

}
