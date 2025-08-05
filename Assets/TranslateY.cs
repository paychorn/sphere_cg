using UnityEngine;

public class TranslateY : MonoBehaviour
{
    public Vector3 moveDirection = Vector3.up; 
    public float distance = 3f;                   
    public float speed = 2f;                    
    public bool MoveDownward = false;            

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance);
        if (MoveDownward) {
            transform.position = startPos - moveDirection.normalized * offset;
        } else {
            transform.position = startPos + moveDirection.normalized * offset;
        }
    }
}