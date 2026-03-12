using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wings_Passive_Item : Passive_Item
{
    protected override void ApplyModifier()
    {
        player.currentMoveSpeed *= 1 + passiveItemData.Multiplier / 100f;
    }
}
