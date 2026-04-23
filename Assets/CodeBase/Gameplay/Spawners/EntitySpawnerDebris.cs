using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using Common;


namespace SpaceShooter
{
    

    public class EntitySpawnerDebris : SingletonBase<EntitySpawnerDebris>
    {
        [SerializeField] private DestructibleBase m_DebrisPrefabs;
        [SerializeField] private CircleArea m_Area;
        [SerializeField] private int m_NumDebris;
        [SerializeField] public float m_RandomSpeed;
        [SerializeField] private Size m_Size;

        

        private void Start()
        {
            for (int i = 0; i < m_NumDebris; i++)
            {
                SpawnDebrie();
            }
        }

        private void SpawnDebrie()
        {
            
            GameObject debries = Instantiate(m_DebrisPrefabs.gameObject);

            debries.transform.position = m_Area.GetRandomInsideZone();

            Rigidbody2D rg = debries.GetComponent<Rigidbody2D>();

            if(rg != null && m_RandomSpeed != 0) 
                rg.velocity = (Vector2)UnityEngine.Random.insideUnitCircle * m_RandomSpeed;
        }

        public void OnDebrieDead()
        {
            SpawnDebrie();
        }
            
    }


    
}

