using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public Vector3 target;
    public float speed = 180f;

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            Destroy(gameObject);
        }
    }
}