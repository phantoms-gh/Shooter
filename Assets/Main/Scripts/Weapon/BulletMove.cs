using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public Vector3 target;
    public float speed = 60f;

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.25f)
        {
            Destroy(gameObject);
        }
    }
}