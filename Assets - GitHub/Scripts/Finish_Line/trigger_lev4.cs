using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class trigger_lev4 : MonoBehaviour
{
    public level_II level;
    public GameObject canvas;
    public GameObject flame1;
    public GameObject flame2;
    public GameObject flame3;
    public GameObject flame4;
    public rotation rotation;
    public GameObject move_canvas;
    public GameObject car;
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
            level.unlock_5();
            StartCoroutine(canva());
            StartCoroutine(rotation.finish_rotate());
            move_canvas.SetActive(false);
            car.SetActive(false);
            flame1.SetActive(true);
            flame2.SetActive(true);
            flame3.SetActive(true);
            flame4.SetActive(true);

        }
    }
    public void nextlevel()
    {
        SceneManager.LoadScene(7);
    }
    public void restartlevel()
    {
        SceneManager.LoadScene(6);
    }
    public IEnumerator canva()
    {
        canvas.SetActive(false);
        yield return new WaitForSeconds(5);
        canvas.SetActive(true);
    }
}
