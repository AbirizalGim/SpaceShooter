using UnityEngine;

public class MenuShipMovement : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float moveRangeX = 2f;
    public float moveRangeY = 1f;
    public float changeDirectionTime = 2f;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float timer;

    void Start()
    {
        startPosition = transform.position;
        ChangeTarget();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        timer += Time.deltaTime;

        if (timer >= changeDirectionTime ||
            Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            ChangeTarget();
        }
    }

    void ChangeTarget()
    {
        targetPosition = startPosition + new Vector3(
            Random.Range(-moveRangeX, moveRangeX),
            Random.Range(-moveRangeY, moveRangeY),
            0f
        );

        timer = 0f;
    }
}