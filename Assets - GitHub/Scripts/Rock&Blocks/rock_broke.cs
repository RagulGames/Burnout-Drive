using UnityEngine;

public class rock_broke : MonoBehaviour
{
    public GameObject presphere;
    private Transform spark;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("rock"))
        {
            Debug.Log("ss");
        }
    }
}
