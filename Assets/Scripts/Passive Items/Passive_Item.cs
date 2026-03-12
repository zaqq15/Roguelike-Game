using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Passive_Item : MonoBehaviour
{
    protected Player_Stats player;
    public PassiveItemScriptableObject passiveItemData;

    protected virtual void ApplyModifier()
    {
        // apply boost value to appropriate stat in the child classes
    }
    void Start()
    {
        player = FindObjectOfType<Player_Stats>();
        ApplyModifier();
    }

}
