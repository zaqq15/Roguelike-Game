using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health_Potion : Pickup, iCollectible
{
    public int healthToRestore;

    public void collect()
    {
        Player_Stats player = FindObjectOfType<Player_Stats>();
        player.RestoreHealth(healthToRestore);

    }

    
}
