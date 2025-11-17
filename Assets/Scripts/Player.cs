using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;


public class Player : MonoBehaviour {
    [SerializeField] private Rigidbody rigid;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dashSpeed = 5f;
    [SerializeField] private float turnSpeed = 360f;

    [SerializeField] private float dashDur = 0.3f;
    [SerializeField] private float dashCool = 1f;
    
    private float dashTime = 0f;
    private float dCoolTime = 0f;

    private Vector3 input;
    private Vector3 direction;

    Renderer PlayerRend;

    public static float bottomY = -30;

    public bool isDashing => dashTime > 0f;
    private bool isCooling => dCoolTime > 0f;

    private void Update() {
        GatherInput();
        Look();
        Blink();

        if (transform.position.y < bottomY) {
            Destroy(this.gameObject);
            SceneManager.LoadScene("SampleScene"); 
        }
    }

    private void FixedUpdate() {
        if (dashTime > 0) {
            dashTime -= Time.fixedDeltaTime;
        }

        if (dCoolTime > 0) {
            dCoolTime -= Time.fixedDeltaTime;
        }

        if (!isDashing)
        {
            Move();
        }

        else {
            Dash();
        }
    }

    private void GatherInput()
    {
        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing && input != Vector3.zero && !isCooling) {
            direction = input.normalized;
            dashTime = dashDur;
            dCoolTime = dashCool;

        }
    }

    private void Look()
    {
        if (input == Vector3.zero) return;

        var rot = Quaternion.LookRotation(input.ToIso(), Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, turnSpeed * Time.deltaTime);
    }

    private void Move() {
        rigid.MovePosition(transform.position + transform.forward * input.normalized.magnitude * speed);
    }

    private void Dash() {
        rigid.MovePosition(transform.position + transform.forward * direction.normalized.magnitude * dashSpeed);

    }

    void OnCollisionEnter(Collision col) {
        if (isDashing && col.gameObject.CompareTag("Enemy")) {
            Destroy(col.gameObject);
        }

        if (!isDashing && col.gameObject.CompareTag("Enemy")) {
            Destroy(this.gameObject);
            SceneManager.LoadScene("SampleScene");
        }
    }

    private void Blink() {
        PlayerRend = GetComponent<Renderer>();

        if (isCooling) {
            if (Time.fixedTime % 0.6 < 0.1) {
                PlayerRend.enabled = false;
            }
            else {
                PlayerRend.enabled = true;
            }
        }

        if (!isCooling) {
            PlayerRend.enabled = true;
        }
    }

}


public static class Helpers
{
    private static Matrix4x4 isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 input) => isoMatrix.MultiplyPoint3x4(input);
}

