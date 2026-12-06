using UnityEngine;
using UnityEngine.SceneManagement;
public class menu_selection : MonoBehaviour
{
    public GameObject isredcine;
    public coin_manager coin_Manager;
    
   
    public void menu()
    {
        if (isredcine.activeSelf == false)
        {
          SceneManager.LoadScene(1);
        }
        if (isredcine.activeSelf == true && coin_Manager.unlocked == true)
        {
          SceneManager.LoadScene(2);
        }
       
    }
    public void buy()
    {
       
            coin_Manager.unlock();

    }

}
