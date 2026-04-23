using UnityEngine;



namespace Common
{
    public abstract class ProjectileBase : Entity
    {
        [SerializeField] private float m_Velocity;
        [SerializeField] private float m_Lifetime;
        [SerializeField] protected int m_Damage;
        

        protected virtual void OnHit(DestructibleBase destructible) { }
        protected virtual void OnHit(Collider2D collider2D) { }
        protected virtual void  OnProjectileLifeEnd(Collider2D col, Vector2 pos) { }

        protected float m_Timer;
        protected DestructibleBase m_parent;

        protected virtual void Update()
        {
            float stepLength = m_Velocity * Time.deltaTime;

            Vector2 step = transform.up * stepLength;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up, stepLength);

            if (hit)
            {
                OnHit(hit.collider);
                DestructibleBase dess = hit.collider.transform.root.GetComponent<DestructibleBase>();
                if (dess != null && dess  != m_parent)
                {
                    dess.ApplyDamage(m_Damage);
                    OnHit(dess);

                    
                }
                OnProjectileLifeEnd(hit.collider, hit.point);
            }

            m_Timer += Time.deltaTime;

            if (m_Timer > m_Lifetime)
                OnProjectileLifeEnd(hit.collider, hit.point);

            transform.position += new Vector3(step.x, step.y, 0);
        }

        

        public void SetParentShooter(DestructibleBase parent)
        {
            m_parent = parent;
        }

        

    }
}
