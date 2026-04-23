using SpaceShooter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerupStats : Powerup
{
    public enum EffectType
    {
        AddAmmo,
        AddEnergy,
        AddSpeed,
        BeInvulnerable
    }

    [SerializeField] private EffectType m_EffectType;

    [SerializeField] private float m_Value;
    [SerializeField] private int m_ValueSpeedBoost;
    [SerializeField] private int m_ValueTimeBoost;
    protected override void OnPickedUp(SpaceShip ship)
    {
        if(m_EffectType == EffectType.AddEnergy)
            ship.AddEnetgy((int)m_Value);

        if (m_EffectType == EffectType.AddAmmo) 
            ship.AddAmmo((int)m_Value);
        if (m_EffectType == EffectType.AddSpeed)
            ship.AddSpeed(m_ValueSpeedBoost, m_ValueTimeBoost);
        if (m_EffectType == EffectType.BeInvulnerable)
            ship.BecomingInvulnerable();


    }
}
