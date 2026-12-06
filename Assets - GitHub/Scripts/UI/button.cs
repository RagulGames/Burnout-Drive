using System.Collections;
using UnityEngine;

public class button : MonoBehaviour
{
    public GameObject button1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button1.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void sound()
    {
        StartCoroutine(onsound());
    }
    public IEnumerator onsound()
    {
        button1.SetActive(true);
        yield return new WaitForSeconds(3);
        button1.SetActive(false);
    }
}
