using UnityEngine;

public class TranslateX : MonoBehaviour
{
    public Vector3 moveDirection = Vector3.right; 
    public float distance = 3f;                   
    public float speed = 2f;                    
    public bool MoveToLeft = false;            

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance);
        if (MoveToLeft) {
            transform.position = startPos - moveDirection.normalized * offset;
        } else {
            transform.position = startPos + moveDirection.normalized * offset;
        }
    }
}