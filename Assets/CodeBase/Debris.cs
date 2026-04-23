using UnityEngine;
using Common;


namespace SpaceShooter
{
    public enum Size
    {
        Small,
        Mid,
        Big
    }
    public class Debris : Destructible
    {
        private Size m_Size;
        [SerializeField] private float m_RandomSpeed;
        //[SerializeField] private Debris debrisPrefab;

        
        protected override void Awake()
        {
            base.Awake();
            EventOnDeath.AddListener(OnStoneDestroyted);
            SetSize((Size)Random.Range(0, 3));
            this.enabled = true;
            CircleCollider2D coll = GetComponentInChildren<CircleCollider2D>();
            if (coll != null)
            {
                coll.enabled = true;
            }

        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            EventOnDeath.RemoveListener(OnStoneDestroyted);
        }

        

        private void OnStoneDestroyted(Vector3 deathPosition)
        {
            if (m_Size != Size.Small)
            {
                SpawnStones();
            }
            else  if (EntitySpawnerDebris.Instance != null)
            {
                EntitySpawnerDebris.Instance.OnDebrieDead();
            }
                

                Destroy(gameObject);
        }

        private void SpawnStones()
        {
            for(int i = 0; i < 2; i++)
            {
                Debris debris = Instantiate(this, transform.position, Quaternion.identity);
                debris.SetSize(m_Size - 1);
                debris.maxHitPoints = Mathf.Clamp(maxHitPoints / 2, 1, maxHitPoints);
                Rigidbody2D rg = debris.GetComponent<Rigidbody2D>();


                if (rg != null && m_RandomSpeed != 0)
                    rg.velocity = (Vector2) UnityEngine.Random.insideUnitCircle *
                                                                    m_RandomSpeed;
            }
        }

        private void SetSize(Size size)
        {
            if (size < 0) return;
            transform.localScale = GetVectorFromSize(size);
            this.m_Size = size;
        }


        private Vector3 GetVectorFromSize(Size size)
        {
            if(size == Size.Big) return new Vector3(1, 1, 1);
            if(size == Size.Mid) return new Vector3(0.5f, 0.5f, 0.5f);
            if(size == Size.Small) return new Vector3(0.25f, 0.25f, 0.25f);
            
            return Vector3.one;
        }
    }
}
