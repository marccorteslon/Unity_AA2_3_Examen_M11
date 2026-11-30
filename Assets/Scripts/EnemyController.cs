using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float stoppingDistance;

    public GameObject[] playerPos;

    public GameObject player;
    public float rotationSpeed;
    public float dist = 0f;

    // Componentes para desactivar

    private Rigidbody rb;
    private Animator anim;
    private CapsuleCollider coll;
    private EnemyController enemyCont;
    
    private void Start()
    {

    }

    private void Update()
    {
        playerPos = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject ply in playerPos)  // Encontrar player
        {
            player = ply;
        }

        if (player != null)
        {
            transform.LookAt(player.transform);
        }
    }

    public void Kill()
    {
        //GetComponent<Rigidbody>().enabled = false;
        GetComponent<Collider>().enabled = false;
        GetComponent<Animator>().enabled = false;
    }
}
