using UnityEngine;
using UnityEngine.SceneManagement;
public class oncollider : MonoBehaviour
{
    public GameObject canvas;
    public carcontroller controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale == 0)
        {
            canvas.SetActive(true);
        }
        if(controller.yes == true && Time.timeScale == 0)
        {
            Time.timeScale = 1;
            canvas.SetActive(false);
        }
        if(controller.no == true && Time.timeScale == 0)
        {
            SceneManager.LoadScene(1);
            canvas.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("car"))
        {
            Time.timeScale = 0;
        }
    }
}
