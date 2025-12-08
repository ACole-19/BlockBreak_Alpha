using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Rigidbody rigid;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float maxDist = 10f;
    //[SerializeField] private float minDist = 2f;

    public float bottomY = -30f;
    public Transform Player;



    //public State curState;

    private void Update()
    {
        transform.LookAt(Player);

        if (Vector3.Distance(transform.position, Player.position) <= maxDist) {
            transform.position += transform.forward * speed * Time.deltaTime;
        }       
    }
}

