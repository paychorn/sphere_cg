using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject ballPrefab;           // Drag your ball prefab here in the Inspector
    public float shootForce = 10000f;       // Strength of the shot
    public float fireRate = 1f / 3f;        // 3 shots per second max

    private float lastShotTime = 0f;

    void Update()
    {
        // Check for mouse click or screen tap
        bool isFiring = Input.GetMouseButtonDown(0) || Input.touchCount > 0;

        if (isFiring && Time.time >= lastShotTime + fireRate)
        {
            ShootBall();
            lastShotTime = Time.time;
        }
    }

    void ShootBall()
    {
        if (ballPrefab == null) return;

        // Spawn ball slightly in front of the camera to avoid colliding with it
        Vector3 spawnPosition = transform.position + transform.forward * 0.5f;
        GameObject ballInstance = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);

        // Cast a ray from the camera toward the mouse/touch position
        Ray ray;
        if (Input.touchCount > 0)
        {
            ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
        }
        else
        {
            ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        }

        RaycastHit hit;
        Vector3 targetDirection;

        if (Physics.Raycast(ray, out hit))
        {
            targetDirection = (hit.point - spawnPosition).normalized;
        }
        else
        {
            targetDirection = ray.direction;
        }

        // Apply force to shoot the ball
        Rigidbody rb = ballInstance.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(targetDirection * shootForce);
        }
    }
}