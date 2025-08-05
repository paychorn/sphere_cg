using UnityEngine;
using System.Collections;

public class Glass : MonoBehaviour
{
    [SerializeField] private ShatteredGlass shatteredVersion;
    [ContextMenu("Break")]

    public void Break(){
        ShatteredGlass shatteredGlass = Instantiate(shatteredVersion, transform.position, transform.rotation);
        shatteredGlass.transform.localScale = transform.localScale;
        Destroy(gameObject);
    }

    public void Break(Vector3 projectilePosition){
    ShatteredGlass shatteredGlass = Instantiate(shatteredVersion, transform.position, transform.rotation);
    shatteredGlass.transform.localScale = transform.localScale;
    StartCoroutine(DelayedForce(shatteredGlass, projectilePosition));
    Destroy(gameObject);
}

private IEnumerator DelayedForce(ShatteredGlass shatteredGlass, Vector3 projectilePosition){
    yield return null; // Wait one frame
    shatteredGlass.ApplyForce(projectilePosition);
}
}
 