using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Collector : MonoBehaviour
{
    Player_Stats player;
    CircleCollider2D playerCollector;
    public float pullSpeed;

    void Start()
    {
        player = FindObjectOfType<Player_Stats>();
        playerCollector = GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        playerCollector.radius = player.currentMagnet;
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        // check if the other game object has the iCollectbile interface
        if(col.gameObject.TryGetComponent(out iCollectible collectible))
        {
            // pulling animation
            // gets rigidbody2d component on the item
            Rigidbody2D rb = col.gameObject.GetComponent<Rigidbody2D>();
            // vector2 points from the item to the player
            Vector2 forceDirection = (transform.position - col.transform.position).normalized;
            // applies force to iten in forceDirection with pullspeed
            rb.AddForce(forceDirection * pullSpeed);

            // if it does, call collect method
            collectible.collect();
        }
    }
}
