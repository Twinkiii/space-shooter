using SpaceShooter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelCompletionScore : LevelCondition
{
    [SerializeField] private int m_Scrore;
    public int Score => m_Scrore;
    public override bool isCompleted
    {
        get
        {
            if(Player.Instance.ActiveShip == null) return false;
            if(Player.Instance.Score >= m_Scrore)
            {
                return true;
            }
            return false;
        }
    }
}
