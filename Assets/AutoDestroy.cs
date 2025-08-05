using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
   [SerializeField] private float timeToLive = 100f;

   protected virtual void Awake() {
      Destroy(gameObject, timeToLive); 
   }
}