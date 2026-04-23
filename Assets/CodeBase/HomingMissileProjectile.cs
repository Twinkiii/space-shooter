using Unity.VisualScripting;
using UnityEngine;
using Common;


namespace SpaceShooter
{
    public class HomingMissileProjectile : Projectile
    {
        [SerializeField] private float m_HomingAngleSpeed;
        [SerializeField] private float m_HomingRange;

        private Transform m_Target;

        
        private void Start()
        {
            FindTarget();
        }

        protected override void Update()
        {

            if (m_Target == null)
            {
                FindTarget();

            }
            else
            {
                Vector2 dir = (m_Target.position - transform.position).normalized;
                float angle = Vector2.SignedAngle(transform.up, dir);
                float rotationStep = Mathf.Clamp(angle, -m_HomingAngleSpeed * Time.deltaTime,
                                                       m_HomingAngleSpeed * Time.deltaTime);
                transform.Rotate(0, 0, rotationStep);
            }
            CheckCollision();
            base.Update();
        }

        private void CheckCollision()
        {
            float checkRadius = 0.7f;
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, checkRadius);
            foreach (var hit in hits)
            {
                Destructible dest = hit.transform.root.GetComponent<Destructible>();
                if (dest != null && dest != m_parent)
                {
                    dest.ApplyDamage(m_Damage);
                    if (m_parent == Player.Instance.ActiveShip)
                    {
                        Player.Instance.AddScore(dest.ScoreValue);
                        if (dest is SpaceShip)
                        {
                            if (dest.HitPoints <= 0)
                                Player.Instance.AddKill();
                        }
                    }
                    OnProjectileLifeEnd(hit, transform.position);
                    return;
                }
            }
        }

        private void FindTarget()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position,
                                                                m_HomingRange);
            float closestDistance = Mathf.Infinity;
            foreach(var collider in colliders)
            {

                if (collider.transform.root.TryGetComponent<DestructibleBase>(out var des) && des != m_parent)
                {
                    float distance = Vector2.Distance(transform.position, des.transform.position);

                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        m_Target = des.transform;
                    }
                }
            }
            
        }
    }
}
