using UnityEngine;

public class Plane: MonoBehaviour
{
    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Glass"))
        {
            // Set the velocity of the plane to zero
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero; // Stop rotation as well
            }
        }
        else if (collision.gameObject.CompareTag("Ball"))
        {
            // Bounce logic here
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
            }
        }
   }
}


