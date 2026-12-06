using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class trigger_level_3 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject canvas;
    public rotation rotation;
    public GameObject flame1;
    public GameObject flame2;
    public GameObject flame3;
    public GameObject flame4;
    public GameObject move_canvas;
    void Start()
    {
        canvas.SetActive(false);
        flame1.SetActive(false);
        flame2.SetActive(false);
        flame3.SetActive(false);
        flame4.SetActive(false);
        move_canvas.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "car")
        {

            StartCoroutine(canva());
            StartCoroutine(rotation.finish_rotate());
            move_canvas.SetActive(false);
            flame1.SetActive(true);
            flame2.SetActive(true);
            flame3.SetActive(true);
            flame4.SetActive(true);


        }
    }
    public IEnumerator canva()
    {
        canvas.SetActive(false);
        yield return new WaitForSeconds(5);
        canvas.SetActive(true);
    }
    public void nextlevel()
    {
        SceneManager.LoadScene(10);
    }
    public void restartlevel()
    {
        SceneManager.LoadScene(9);
    }

}