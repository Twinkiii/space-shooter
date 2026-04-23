using UnityEngine;



namespace Common
{
    public abstract class TurretBase : MonoBehaviour
    {
        protected float m_RefireTimer;
        public bool CanFire => m_RefireTimer <= 0;

        protected abstract void CreateAndMoveProjectile(); // Абстрактный метод

        private void Update()
        {
            if (m_RefireTimer > 0)
                m_RefireTimer -= Time.deltaTime;
        }

        public void Fire()
        {
            if (CanFire)
            {
                CreateAndMoveProjectile();
                // sfx
            }
        }
    }
}

