using System.Collections.Generic;
using UnityEngine;

public class P_SkillRangeCheck : RangeCheck
{
 

    protected PlayerCombat playerCombat;


    protected override void Start()
    {
        base.Start();
        playerCombat = GetComponentInParent<PlayerCombat>();
    }
    

    protected override void Update()
    {
 
    }
    public void processCheck(int value)
    {
        if (animConverter.currentState == PlayerState.Purple)
        {
            if (value == 0)
            {
                boxCollider2D.enabled = false;
            }
            else if (value == 1)
            {   
                boxCollider2D.enabled = true;
                boxCollider2D.size = new Vector2(8.3f, 2.45f);
                boxCollider2D.offset = new Vector2(2.14f, 0.85f);
            }
            else if (value == 2)
            {
                boxCollider2D.enabled = true;
                boxCollider2D.size = new Vector2(8.6f, 3);
                boxCollider2D.offset = new Vector2(2.3f, 0.44f);
            }
        }
    }
}
