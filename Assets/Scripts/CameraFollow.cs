using UnityEngine;

public class Camera : MonoBehaviour {
    [SerializeField] private Rigidbody rigid;
    [SerializeField] private float camDis = 5f;

    void LateUpdate() {
        if (rigid) {
            Vector3 camPos = rigid.position - (transform.rotation * Vector3.forward * camDis);
            transform.position = Vector3.Lerp(transform.position, camPos, Time.deltaTime * 2);
        }
    
    }
}
