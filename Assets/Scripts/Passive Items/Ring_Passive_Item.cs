using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ring_Passive_Item : Passive_Item
{
    protected override void ApplyModifier()
    {
        player.currentMight *= 1 + passiveItemData.Multiplier / 100f;
    }
}
