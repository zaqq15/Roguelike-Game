using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{
    Enemy_Stats enemy;
    Transform player;
    

    void Start()
    {
        enemy = GetComponent<Enemy_Stats>();
        player = FindObjectOfType<Player_Movement>().transform;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemy.currentMoveSpeed * Time.deltaTime); // move enemy towards player consistently
    }
}
