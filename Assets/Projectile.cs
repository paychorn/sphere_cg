using UnityEngine;

public class Projectile : MonoBehaviour
{
   private void OnCollisionEnter(Collision collision) {
    foreach (ContactPoint contact in collision.contacts)
        {
            if(collision.gameObject.TryGetComponent(out Glass glass)) {
                Debug.Log("Collision Point: " + contact.point);
                glass.Break(transform.position);
            }

        }
   }
}
