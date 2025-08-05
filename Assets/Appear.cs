using System.Collections;
using UnityEngine;

public class Appear : MonoBehaviour
{
    [SerializeField] public GameObject targetObject;
    [SerializeField] public float delayInSeconds;
    [SerializeField] public float moveDistance;        
    [SerializeField] public float moveDuration;       

    void Start()
    {
        StartCoroutine(MoveUpAfterDelay());
    }

    IEnumerator MoveUpAfterDelay()
    {
        yield return new WaitForSeconds(delayInSeconds);

        Vector3 startPos = targetObject.transform.position;
        Vector3 endPos = startPos + Vector3.up * moveDistance;

        float elapsed = 0f;
        if (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            targetObject.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
    }
}