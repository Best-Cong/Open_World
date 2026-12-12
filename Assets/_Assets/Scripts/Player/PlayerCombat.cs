using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private PlayerRoot playerRoot;
    private void Awake()
    {
        this.playerRoot = GetComponent<PlayerRoot>();
    }
    public void Choose(float number)
    {
        Debug.Log(number);
    }
    public void BasicAttackDown()
    {

    }
    public void BasicAttackUp()
    {

    }

    public void Skill_1Down()
    {

    }
    public void Skill_1Up()
    {

    }

    public void Skill_2Down()
    {

    }
    public void Skill_2Up()
    {

    }

    public void Skill_3Down()
    {

    }
    public void Skill_3Up()
    {

    }

    public void Skill_4Down()
    {

    }
    public void Skill_4Up()
    {

    }
}
