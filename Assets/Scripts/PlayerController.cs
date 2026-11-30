using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;
   
    InputSystem_Actions input;

   public GameObject[] enemies;

    public float dist = 0f;

    public GameObject enemyToLook;

    private void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();

    }

    void Update()
    {
        Move();

        enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)  // Encontrar enemigo más cercano
        {
            float newDist = Vector3.Distance(enemy.transform.position, transform.position);
            if (newDist < dist)
            {
                enemyToLook = enemy;
            }
            dist = newDist;
        }

        if (enemyToLook != null)
        {
            transform.LookAt(enemyToLook.transform);
        }

        enemies = null;
    }

    private void Move()
    {
        Vector3 mov = input.Player.Move.ReadValue<Vector2>(); // Leer input system

        mov.z = mov.y; // Convertir el eje z en y para que se mueva alante y atrás
        mov.y = 0;

        mov = mov / 100 * speed; // Controlar la velocidad

        transform.position = transform.position+mov;
    }
}
