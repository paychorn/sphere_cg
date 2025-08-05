using UnityEngine;

public class TransformCamera : MonoBehaviour
{
    private Vector3 startPosition = new Vector3(0, 5, 0);
    private Vector3 targetPosition = new Vector3(0, 5, 100);
    private float duration = 15f;
    private float elapsedTime = 1f;

    void Start()
    {
        transform.position = startPosition;
    }

    void Update()
    {
        if (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            t = t * t;

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
        }
        
        if (transform.position == targetPosition) {
            Debug.Log("End Game");
        }
    }
}