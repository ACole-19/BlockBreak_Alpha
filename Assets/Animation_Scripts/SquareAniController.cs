using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquareAniController : MonoBehaviour {
    [SerializeField] private Rigidbody rigid;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float turnSpeed = 360f;
    //[SerializeField] private float maxDist = 10f;
    [SerializeField] private float minDist = 2f;

    public float bottomY = -30f;
    public Transform Player;

    public enum SquareEnemyState
    {
        Idle = 0, Charge = 1, Attack = 2,
        Stun = 3, Turn = 4
    }

    private Animator squareCon;
    private SquareEnemyState curSquareState;

    private void Start() {
        squareCon = GetComponent<Animator>();
        curSquareState = SquareEnemyState.Idle;
    }

    public void SwitchSquareState(SquareEnemyState newState) {
        if (curSquareState == newState) return;

        curSquareState = newState;
        squareCon.SetInteger("State", (int)curSquareState);
    }

    private void Update() {
        if (Vector3.Distance(transform.position, Player.position) >= minDist) {
            transform.LookAt(Player);
            SwitchSquareState(SquareEnemyState.Charge);

            //transform.position += transform.forward * speed * Time.deltaTime;
        }
    }

}
