using UnityEngine;

public class player : MonoBehaviour
{
    public float speed = 0.2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += new Vector3(speed, 0, 0);
        }else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += new Vector3(-speed, 0, 0);
        }
    }
}
