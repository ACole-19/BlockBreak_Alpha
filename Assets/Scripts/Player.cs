using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public static class Helpers
{
    private static Matrix4x4 isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 input) => isoMatrix.MultiplyPoint3x4(input);
}



public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigid;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dashSpeed = 5f;
    [SerializeField] private float turnSpeed = 360f;

    [SerializeField] private float dashDur = 0.3f;
    [SerializeField] private float dashCool = 1f;

    [SerializeField] private float groundCheckDist = 0.5f;
    [SerializeField] private LayerMask groundMask;

    private float dashTime = 0f;
    private float dCoolTime = 0f;
    //private float parryTime = 0f;
    //private float parCoolTime = 0f;

    private Vector3 input;
    private Vector3 direction;
    private Vector3 groundNormal = Vector3.up;
    //private Vector3 lastDir = Vector3.forward;
    Renderer playerRend;
    public Color cubeColor;
    public Color coolDownColor;


    public static float bottomY = -20f;

    public bool isDashing => dashTime > 0f;
    private bool isCooling => dCoolTime > 0f;

    //private bool isParrying => parryTime > 0f;
    //private bool isParryCooling => parCoolTime > 0f;



    private void Start() {
        playerRend = GetComponent<Renderer>();
        rigid = GetComponent<Rigidbody>();
    }
    private void Update() {
        GatherInput();
        Look();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length > 0)
        {
            // Enemies remain
        }
        else
        {
            SceneManager.LoadScene("SampleScene");
        }
        if (transform.position.y < bottomY)
        {
            Destroy(this.gameObject);
            SceneManager.LoadScene("SampleScene");
        }

        if (isCooling) {
            playerRend.material.color = coolDownColor;
        }

        if (!isCooling) {
            playerRend.material.color = cubeColor;

        }
    }

    private void FixedUpdate() {
        if (dashTime > 0) dashTime -= Time.fixedDeltaTime;
        if (dCoolTime > 0) dCoolTime -= Time.fixedDeltaTime;
        //if (parryTime > 0) parryTime -= Time.fixedDeltaTime;
        //if (parCoolTime > 0) parCoolTime -= Time.fixedDeltaTime;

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

        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing && input != Vector3.zero && !isCooling)
        {
            direction = input.normalized;
            dashTime = dashDur;
            dCoolTime = dashCool;

        }
    }

    private void Look() {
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
        if (col.gameObject.CompareTag("Enemy"))
        {
            if (isDashing) {
                Destroy(col.gameObject);
            }
            else {
                Destroy(this.gameObject);
                SceneManager.LoadScene("SampleScene");
            }
        }
    }

}


