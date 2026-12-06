using UnityEngine;

public class coin_buy : MonoBehaviour
{
    public coin_manager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void buy()
    {
        manager.add_coin(-5000);
    }
}
