using UnityEngine;
using UnityEngine.SceneManagement;

public class level_II : MonoBehaviour
{
    public static level_II Instance;
    public bool unlock2;
    public bool unlock3;
    public bool unlock4;
    public bool unlock5;
    public GameObject lock2;
    public GameObject lock3;
    public GameObject lock4;
    public GameObject lock5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
  
    private void Awake()
    {
       
        unlock2 = PlayerPrefs.GetInt("lock2", 0) == 1;
        unlock3 = PlayerPrefs.GetInt("lock3", 0) == 1;
        unlock4 = PlayerPrefs.GetInt("lock4", 0) == 1;
        unlock5 = PlayerPrefs.GetInt("lock5", 0) == 1;
        if (unlock2)
        {
            lock2.SetActive(false);
        }
        if (unlock3)
        {
            lock3.SetActive(false);
        }
        if (unlock4)
        {
            lock4.SetActive(false);
        }
        if (unlock5)
        {
            lock5.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void level_g1()
    {
        SceneManager.LoadScene(3);
    }
    public void level_g2()
    {
        if(lock2.activeSelf == false)
        {
            SceneManager.LoadScene(4);
        }
        
    }
    public void level_g3()
    {
        if (lock3.activeSelf == false)
        {
            SceneManager.LoadScene(5);
        }
    }
    public void level_g4()
    {
        if (lock4.activeSelf == false)
        {
            SceneManager.LoadScene(6);
        }
    }
    public void level_g5()
    {
        if (lock5.activeSelf == false)
        {
            SceneManager.LoadScene(7);
        }
    }
    public void unlock_2()
    {
        PlayerPrefs.SetInt("lock2", 1);
        PlayerPrefs.Save();
        lock2.SetActive(false);
    }
    public void unlock_3()
    {
        PlayerPrefs.SetInt("lock3", 1);
        PlayerPrefs.Save();
        lock3.SetActive(false);
    }
    public void unlock_4()
    {
        PlayerPrefs.SetInt("lock4", 1);
        PlayerPrefs.Save();
        lock4.SetActive(false);
    }
    public void unlock_5()
    {
        PlayerPrefs.SetInt("lock5", 1);
        PlayerPrefs.Save();
        lock5.SetActive(false);
    }
}

