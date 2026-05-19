using UnityEngine;

public class MovePlatform : MonoBehaviour
{
    public Transform point1;
    public Transform point2;
    public float speed = 2f;

    private Transform target;
    private Transform playerOnPlatform;

    void Start()
    {
        target = point2;
    }

    void Update()
    {
        Vector3 delta = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        ) - transform.position;

        transform.position += delta;

        if (playerOnPlatform != null)
            playerOnPlatform.position += delta;

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
            target = (target == point1) ? point2 : point1;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            playerOnPlatform = col.transform;
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            playerOnPlatform = null;
    }
}