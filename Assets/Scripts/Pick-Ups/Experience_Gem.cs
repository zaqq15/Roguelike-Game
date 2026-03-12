using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Experience_Gem : Pickup, iCollectible
{
    public int experienceGranted;

    public void collect()
    {

        Player_Stats player = FindObjectOfType<Player_Stats>();
        player.IncreaseExperience(experienceGranted);
        
    }

}

