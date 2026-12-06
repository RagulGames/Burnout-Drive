
using UnityEngine;


public class booyah : MonoBehaviour
{

    public GameObject flame1;
    public GameObject flame2;
    public GameObject flame3;
    public GameObject flame4;
    public rotation rotation;
    public GameObject canvas;
    void Start()
    {
        flame1.SetActive(false);
        flame2.SetActive(false);
        flame3.SetActive(false);
        flame4.SetActive(false);
        canvas.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "car")
        {
            StartCoroutine(rotation.finish_rotate());
            canvas.SetActive(false);
            flame1.SetActive(true);
            flame2.SetActive(true);
            flame3.SetActive(true);
            flame4.SetActive(true);

        }
    }
  
}


