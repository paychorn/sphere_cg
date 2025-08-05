using UnityEngine;

public class ShatteredGlass : MonoBehaviour
{
    [SerializeField] private float explosiveForce = 100;
    [SerializeField] private float explosiveRadius = 1f;

    public void ApplyForce(Vector3 projectilePosition)
    {
        Collider[] colliders =  Physics.OverlapSphere(projectilePosition, explosiveRadius);
        foreach (Collider collider in colliders)
        {
            Rigidbody rb = collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosiveForce, projectilePosition, explosiveRadius);
            }
        }
        Invoke(nameof(RemoveColliders), 0.5f);
    }

    private void RemoveColliders()
    {
        Collider[] childColliders = GetComponentsInChildren<Collider>();
        foreach (var col in childColliders)
        {
            Destroy(col); // or col.enabled = false;
        }
    }
}
