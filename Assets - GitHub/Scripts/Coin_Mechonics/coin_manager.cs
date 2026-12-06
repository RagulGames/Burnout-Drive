using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class coin_manager : MonoBehaviour
{
    public static coin_manager instance;
    public int coins;
    public Text text;
    public bool unlocked;
    public Image image;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
        coins = PlayerPrefs.GetInt("Coins", 0);
        unlocked = PlayerPrefs.GetInt("unlocked",0) == 1;
        
        update_coin();
        if (unlocked)
        {
            image.enabled = false;
        }
    }
   
    // Update is called once per frame
    public void add_coin(int amount)
    {
        coins += amount;
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.Save();
        text.text = coins.ToString();
        update_coin() ;
    }
    public void update_coin()
    {
        if(text != null)
        {
            text.text = coins.ToString();
        }
        
    }
    public void unlock()
    {
        PlayerPrefs.SetInt("unlocked", 1);
        PlayerPrefs.Save();
        image.enabled = false;
    }
    public void restart_game()
    {
        PlayerPrefs.DeleteKey("Coins");
        PlayerPrefs.DeleteKey("unlocked");

        PlayerPrefs.DeleteKey("lock2");
        PlayerPrefs.DeleteKey("lock3");
        PlayerPrefs.DeleteKey("lock4");
        PlayerPrefs.DeleteKey("lock5");

        PlayerPrefs.Save();

        coins = 0;
        unlocked = false;

        update_coin();

        SceneManager.LoadScene(0);
    }
}
