using System.Collections;
using UnityEngine;

public class rotation : MonoBehaviour
{
    public GameObject centerpoint;
    private bool isrotate;
    public GameObject cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isrotate)
        {
            transform.RotateAround(centerpoint.transform.position, Vector3.up, 75 * Time.deltaTime);
        }
       
    }
   
    public IEnumerator finish_rotate()
    {
        isrotate = true;
        cam.SetActive(true);
        yield return new WaitForSeconds(10);
        cam.SetActive(false);
        isrotate = false;
    }
}
