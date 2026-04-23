using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpaceShooter
{
    /// <summary>
    /// Спавнит префаб системы частич и музыку на месте взрыва коробля
    /// </summary>
    public class ExplosionEffect : MonoBehaviour
    {
        private SpaceShip m_Ship;



        private void Start()
        {
            
            if (m_Ship != null)
                m_Ship.EventOnDeath.AddListener(SpawnExplosionEffect);

        }

        private void SpawnExplosionEffect(Vector3 deathPosition)
        {
            var explosion = Instantiate(this, deathPosition, Quaternion.identity);
            Destroy(explosion);
        }

        public void SetTarget(SpaceShip newTarget)
        {
            if (m_Ship != null)
                m_Ship.EventOnDeath.RemoveListener(SpawnExplosionEffect);
            m_Ship = newTarget;
            if (m_Ship != null)
                m_Ship.EventOnDeath.AddListener(SpawnExplosionEffect);
        }

        
    }
}
