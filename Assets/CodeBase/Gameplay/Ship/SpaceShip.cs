using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;


namespace SpaceShooter
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class SpaceShip : Destructible
    {
        [Header("Space Ship")]
        [SerializeField] private Sprite m_PreviewImage;
        ///<summary>
        /// Масса для автоматической установки у ригида.
        ///</summary>
        [SerializeField] private float m_Mass;
        /// <summary>
        /// Толкающая вперед сила.
        /// </summary>
        [SerializeField] private float m_Thrust;
        /// <summary>
        /// Вращабщая сила.
        /// </summary>
        [SerializeField] private float m_Mobility;
        /// <summary>
        /// Максимальаня линейная скорость.
        /// </summary>
        [SerializeField] private float m_MaxLinearVelocity;
        private float m_MaxBaseLinearVelocity;
        /// <summary>
        /// Максимальная вращательная скорость. В градусах/ceк.
        /// </summary>
        [SerializeField] private float m_MaxAngularVelocity;
        /// <summary>
        /// Сохраненная ссылка на ригид.
        /// </summary>
        private Rigidbody2D m_Rigid;


        [SerializeField] private bool m_IsInvulnerable;


        /// <summary>
        /// Время действия поверапа ускорения.
        /// </summary>
        private float speedPoweruoTime = 0;

        #region Public API
        /// <summary>
        /// Управление линейной тягой. -1.0 до +1.0
        /// </summary>
        public float ThrustControl { get; set; }
        /// <summary>
        /// Управление вращательной тягой. -1.0 до +1.0
        /// </summary>
        public float TorqueControl { get; set; }

        public float MaxLinearVelocity => m_MaxLinearVelocity;
        public float MaxAngularVelocity => m_MaxAngularVelocity;
        public Sprite PreviewImage => m_PreviewImage;

        #endregion

        #region Unity Events

        private void Update()
        {
            if (speedPoweruoTime > 0)
            {
                speedPoweruoTime -= Time.deltaTime;
                if (speedPoweruoTime <= 0)
                    m_MaxLinearVelocity = m_MaxBaseLinearVelocity;
            }

        }
        private void FixedUpdate()
        {
            UpdateRigidBody();

            UpdateEnergyRegen();
        }

        protected override void OnDie()
        {
            if(m_IsInvulnerable == false)
                base.OnDie();
        }

        protected override void Start()
        {
            base.Start();
            m_MaxBaseLinearVelocity = m_MaxLinearVelocity;
            m_Rigid = GetComponent<Rigidbody2D>();
            m_Rigid.mass = m_Mass;
            m_Rigid.inertia = 1;
            InitOffensive();
        }
        #endregion

        private void UpdateRigidBody()
        {
            m_Rigid.AddForce(transform.up * m_Thrust * ThrustControl * Time.fixedDeltaTime, ForceMode2D.Force);

            m_Rigid.AddForce(-m_Rigid.velocity * (m_Thrust / m_MaxLinearVelocity) * Time.fixedDeltaTime, ForceMode2D.Force);

            m_Rigid.AddTorque(m_Mobility * TorqueControl * Time.fixedDeltaTime, ForceMode2D.Force);

            m_Rigid.AddTorque(-m_Rigid.angularVelocity * (m_Mobility/m_MaxAngularVelocity) * Time.fixedDeltaTime, ForceMode2D.Force);
        }


        [SerializeField] private Turret[] m_Turrets;

        public void Fire(TurretMode mode)
        {
            for (int i = 0; i < m_Turrets.Length; i++)
            {
                if (m_Turrets[i].Mode == mode)
                {
                    m_Turrets[i].Fire();
                }
            }
        }

        

        

        [SerializeField] private int m_MaxEnergy;
        [SerializeField] private int m_MaxAmmo;
        [SerializeField] private int m_EnergyRegenPerSecond;

        private float m_PrimaryEnergy;
        private int m_SecondaryAmmo;

        private void InitOffensive()
        {
            m_PrimaryEnergy = m_MaxEnergy;
            m_SecondaryAmmo = m_MaxAmmo;
        }

        public void AddEnetgy(int e)
        {
            m_PrimaryEnergy = Mathf.Clamp(m_PrimaryEnergy + e, 0, m_MaxEnergy);
        }

        public void AddAmmo(int e)
        {
            m_SecondaryAmmo = Mathf.Clamp(m_SecondaryAmmo + e, 0, m_MaxAmmo);
        }

        public void AddSpeed(int e, int y)
        {
            m_MaxLinearVelocity += (float)e;
            speedPoweruoTime = (float)y;
        }

        public void BecomingInvulnerable()
        {
            m_IsInvulnerable = true;
        }

        private void UpdateEnergyRegen()
        {
            m_PrimaryEnergy += (float)m_EnergyRegenPerSecond * Time.fixedDeltaTime;
            m_PrimaryEnergy = Mathf.Clamp(m_PrimaryEnergy, 0, m_MaxEnergy);
        }

        public bool DrawAmmo(int count)
        {
            if (count == 0) return true;

            if(m_SecondaryAmmo >= count)
            {
                m_SecondaryAmmo -= count;
                return true;
            }
            return false;
        }

        public bool DrawEnergy(int count)
        {
            if (count == 0) return true;

            if (m_PrimaryEnergy >= count)
            {
                m_PrimaryEnergy -= count;
                return true;
            }
            return false;
        }

        public void AssignWeapon(TurretProperties props)
        {
            for(int i = 0; i < m_Turrets.Length; i++)
            {
                m_Turrets[i].AssignLoadout(props);
            }
        }



    }
}
