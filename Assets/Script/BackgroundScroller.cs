using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public Transform background1;
    public Transform background2;

    public float scrollSpeed = 0.5f;

    private Camera mainCamera;
    private float backgroundHeight;

    void Start()
    {
        mainCamera = Camera.main;

        SpriteRenderer sr = background1.GetComponent<SpriteRenderer>();
        backgroundHeight = sr.bounds.size.y;
    }

    void Update()
{
    if (Time.timeScale == 0f)
        return;

    float movement = scrollSpeed * Time.deltaTime;

    background1.position += Vector3.down * movement;
    background2.position += Vector3.down * movement;

    float cameraBottom =
        mainCamera.transform.position.y - mainCamera.orthographicSize;

    if (background1.GetComponent<SpriteRenderer>().bounds.max.y < cameraBottom)
    {
        background1.position = new Vector3(
            background1.position.x,
            background2.position.y + backgroundHeight,
            background1.position.z
        );
    }

    if (background2.GetComponent<SpriteRenderer>().bounds.max.y < cameraBottom)
    {
        background2.position = new Vector3(
            background2.position.x,
            background1.position.y + backgroundHeight,
            background2.position.z
        );
    }
}
}