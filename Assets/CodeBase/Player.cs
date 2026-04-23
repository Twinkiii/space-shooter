using JetBrains.Annotations;
using SpaceShooter;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;

public class Player : SingletonBase<Player>
{
    public static SpaceShip SelectedSpaceShip;

    [SerializeField] private int m_NumLives;
    public int NumLives => m_NumLives;
    private FollowCamera m_CameraController;

    public FollowCamera FollowCamera => m_CameraController;

    private ShipInputController m_ShipInputController;

    private Transform m_SpawnPoint;
    
    public SpaceShip ActiveShip => m_Ship;


    [SerializeField] private SpaceShip m_PlayerShipPrefab;
    [SerializeField] private ExplosionEffect m_ExplosionEffect;
    //[SerializeField] private Telleport Telleport1;
    //[SerializeField] private Telleport Telleport2;

    private SpaceShip m_Ship;

    private int m_Score;
    private int m_NumKills;

    public int Score => m_Score;
    public int NumKills => m_NumKills; 

    public SpaceShip ShipPrefab
    {
        get
        {
            if (SelectedSpaceShip == null)
            {
                return m_PlayerShipPrefab;
            }
            else
            {
                return SelectedSpaceShip;
            }
        }
    }

    public void Construct(FollowCamera followCamera, ShipInputController shipInputController, Transform spawnPoint) 
    { 
        m_CameraController = followCamera;
        m_ShipInputController = shipInputController;
        m_SpawnPoint = spawnPoint;
    }


    private void Start()
    {
        Respawn();
    }


    private void OnShipDeath(Vector3 deathPosition)
    {
        m_NumLives--;

        if (m_NumLives > 0) Respawn();
    }

    private void Respawn()
    {
        var newPlayerShip = Instantiate(ShipPrefab, m_SpawnPoint.position, m_SpawnPoint.rotation);

        m_Ship = newPlayerShip.GetComponent<SpaceShip>();
        m_Ship.EventOnDeath.AddListener(OnShipDeath);

        m_CameraController.SetTarget(m_Ship.transform);
        m_ShipInputController.SetTargetShip(m_Ship);
        m_ExplosionEffect.SetTarget(m_Ship);
        //Telleport1.SetTargetShip(m_Ship);
        //Telleport2.SetTargetShip(m_Ship);

    }

    public void AddKill()
    {
        m_NumKills += 1;
    }

    public void AddScore(int num)
    {
        m_Score += num;
    }
}
