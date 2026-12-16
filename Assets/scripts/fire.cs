using UnityEngine;

public class fire : MonoBehaviour
{
    public float speed = 0.4f;
    public float bound = -60;

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position -= new Vector3(speed, 0, 0);
        if (transform.position.x < bound) Destroy(this.gameObject);
    }
}
