using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;


namespace SpaceShooter
{
    public class Turret : TurretBase
    {
        [SerializeField] protected TurretMode m_Mode;
        public TurretMode Mode => m_Mode;

        [SerializeField] protected TurretProperties m_TurretProperties;
        private SpaceShip m_Ship;

        private void Start()
        {
            m_Ship = transform.root.GetComponent<SpaceShip>();
        }

        protected override void CreateAndMoveProjectile()
        {
            if (m_TurretProperties == null) return;
            if (!m_Ship.DrawAmmo(m_TurretProperties.AmmoUsage)) return;
            if (!m_Ship.DrawEnergy(m_TurretProperties.EnergyUsage)) return;

            Projectile projectile = Instantiate(m_TurretProperties.ProjectilePrefab).GetComponent<Projectile>();
            projectile.transform.position = transform.position;
            projectile.transform.up = transform.up;
            projectile.SetParentShooter(m_Ship);

            m_RefireTimer = m_TurretProperties.RateOfFire;
        }

        public void AssignLoadout(TurretProperties props)
        {
            if (m_Mode == props.Mode)
            {
                m_TurretProperties = props;
                m_RefireTimer = 0;
            }
        }
    }
}
