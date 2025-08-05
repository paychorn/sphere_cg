using UnityEngine;

public class StopCamera : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Glass"))
        {
            Debug.Log("Camera hit by glass");
            Time.timeScale = 0f;
        }
    }
}