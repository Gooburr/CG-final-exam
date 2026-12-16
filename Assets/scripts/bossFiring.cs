using UnityEngine;

public class bossFiring : MonoBehaviour
{
    public int framesToFire = 50;
    private int timer;
    public GameObject fireball;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = framesToFire;
        if (fireball == null) Debug.LogError("Set the fireball!!");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (timer == 0)
        {
            timer = framesToFire;
            Instantiate(fireball, this.transform);
        }
        else timer--;
        
    }
}
