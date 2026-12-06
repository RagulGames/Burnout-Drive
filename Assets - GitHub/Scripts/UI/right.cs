using UnityEngine;

public class right : MonoBehaviour
{
    public GameObject cam;
    private void Start()
    {
        cam.SetActive(false);
    }
    public void rightside()
    {
        cam.SetActive(true);
    }
}


