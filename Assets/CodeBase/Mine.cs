using Common;
using UnityEngine;

namespace SpaceShooter
{
    public class Mine : Projectile
    {
        [SerializeField] private float m_Radius;
        [SerializeField] private float m_ExactDamage;

        protected override void Update()
        {
            if (Input.GetKey(KeyCode.Q))
                CalculateTheDamage();
        }

        private void CalculateTheDamage()
        {
            Collider2D[] purposes = Physics2D.OverlapCircleAll(transform.position, m_Radius);

            foreach(var purpose in purposes)
            {
                if (purpose.transform.root.TryGetComponent<DestructibleBase>(out var des))
                {
                    float dist = Vector2.Distance(transform.position, des.transform.position);
                    des.ApplyDamage((int)(m_ExactDamage / (dist / m_Radius)));
                    
                    Destroy(gameObject);
                }
                    
                
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            UnityEditor.Handles.color = Color.yellow;
            UnityEditor.Handles.DrawSolidDisc(transform.position, transform.forward, m_Radius);
        }
#endif
    }
}
