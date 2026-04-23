
using Unity.VisualScripting;
using UnityEngine;
using Common;

namespace SpaceShooter
{
    [RequireComponent(typeof(SpaceShip))]
    public class AIController : MonoBehaviour
    {
        public enum AIBehaviour
        {
            Null,
            Patrol
        }

        [SerializeField] private AIBehaviour m_AIBehaviour;
        [SerializeField] private AIPointPatrol m_PointPatrol;

        [Range(0.0f, 1.0f)]
        [SerializeField] private float m_NavigationLinear;

        [Range(0.0f, 1.0f)]
        [SerializeField] private float m_NavigationAngular;

        [SerializeField] private float m_RandomSelectMovePointTime;
        [SerializeField] private float m_FindNewTargetTime;
        [SerializeField] private float m_ShootDelay;
        [SerializeField] private float m_EvadeRayLength;

        #region PatrolRouteInformation
        [SerializeField] private Transform[] m_PatrolRoute_01;
        [SerializeField] private Transform[] m_PatrolRoute_02;
        [SerializeField] private Transform[] m_PatrolRoute_03;
        [SerializeField] private float distanceThreshold;
        private int m_IndexPointPatrol = 0;
        [Range(1, 4)]
        [SerializeField] private int m_NumberOfPatrolRoute;
        #endregion


        [SerializeField] private float m_ProjectileVelocity;




        private SpaceShip m_Ship;
        private Vector3 m_MovePosition;
        private DestructibleBase m_SelectedTargert;

        private Common.Timer m_RandomizeDirectionTimer;
        private Common.Timer m_FireTimer;
        private Common.Timer m_FindNewTargetTimer;


        private void Start()
        {
            m_Ship = GetComponent<SpaceShip>();
            InitTimer();
        }

        private void Update()
        {
            UpdateTimers();
            UpdateAi();

        }

        private void UpdateAi()
        {
            if(m_AIBehaviour == AIBehaviour.Patrol)
            {
                UpdateBehaviourPatrol();
            }
        }

        private void UpdateBehaviourPatrol()
        {
            
            ActionFindMovePosition();
            ActionControlShip();
            ActionFindNewAttackTarget();
            ActionFire();
            ActionEnadeCollision();
        }


        private void ActionFindMovePosition()
        {
            if (m_AIBehaviour == AIBehaviour.Patrol)
            {
                if (m_SelectedTargert != null)
                {
                    m_MovePosition = MakeLead(m_SelectedTargert);
                }
                else
                {
                    if (m_PointPatrol != null)
                    {
                        
                        if (m_NumberOfPatrolRoute == 1)
                        {
                            m_MovePosition = m_PatrolRoute_01[m_IndexPointPatrol].position;
                            if (Vector3.SqrMagnitude(m_Ship.transform.position - m_PatrolRoute_01[m_IndexPointPatrol].position) <
                                                                                           distanceThreshold * distanceThreshold)
                                m_IndexPointPatrol += 1;

                            if (m_IndexPointPatrol >= m_PatrolRoute_01.Length) m_IndexPointPatrol = 0;
                        }
                        if (m_NumberOfPatrolRoute == 2)
                        {
                            m_MovePosition = m_PatrolRoute_02[m_IndexPointPatrol].position;
                            if (Vector3.SqrMagnitude(m_Ship.transform.position - m_PatrolRoute_02[m_IndexPointPatrol].position) <
                                                                                            distanceThreshold * distanceThreshold)
                                m_IndexPointPatrol++;
                            if (m_IndexPointPatrol >= m_PatrolRoute_02.Length) m_IndexPointPatrol = 0;
                        }
                        if (m_NumberOfPatrolRoute == 3)
                        {
                            m_MovePosition = m_PatrolRoute_03[m_IndexPointPatrol].position;
                            if (Vector3.SqrMagnitude(m_Ship.transform.position - m_PatrolRoute_03[m_IndexPointPatrol].position) <
                                                                                           distanceThreshold * distanceThreshold)
                                m_IndexPointPatrol++;
                            if (m_IndexPointPatrol >= m_PatrolRoute_03.Length) m_IndexPointPatrol = 0;
                        }
                        if (m_NumberOfPatrolRoute == 4)
                        {
                            ActionFindRandomNextPoint();
                        }
                      
                    }
                   
                }
            }
        }


        private Vector3 MakeLead(DestructibleBase target)
        {
            Rigidbody2D rg = target.transform.root.GetComponent<Rigidbody2D>();
            float timeToTarget = (Vector2.Distance(transform.position, target.transform.position)) / m_ProjectileVelocity;
            Vector3 leadPosition = target.transform.position + (Vector3)rg.velocity * timeToTarget;
            return leadPosition;
        }

        private void ActionFindRandomNextPoint()
        {
            bool isInsidePatrolZone = (m_PointPatrol.transform.position - transform.position).sqrMagnitude < m_PointPatrol.Radius * m_PointPatrol.Radius;
            if (isInsidePatrolZone)
            {
                if (m_RandomizeDirectionTimer.IsFinished)
                {
                    Vector2 newPoint = UnityEngine.Random.insideUnitSphere * m_PointPatrol.Radius + m_PointPatrol.transform.position;
                    m_MovePosition = newPoint;
                    m_RandomizeDirectionTimer.Restart();
                }
            }
            else
            {
                m_MovePosition = m_PointPatrol.transform.position;
            }
        }

        private void ActionEnadeCollision()
        {
            if(Physics2D.Raycast(transform.position, transform.up, m_EvadeRayLength))
            {
                m_MovePosition = transform.position + transform.right * 100.0f;
            }
        }


        private void ActionControlShip()
        {
             m_Ship.ThrustControl = m_NavigationLinear;
             m_Ship.TorqueControl = ComputeAliginTorqueNormalized(m_MovePosition, m_Ship.transform) * m_NavigationAngular;
        }

        private const float MAX_ANGLE = 45.0f;

        private static float ComputeAliginTorqueNormalized(Vector3 targetPosition, Transform ship)
        {
            Vector2 localTargetPosition = ship.InverseTransformPoint(targetPosition);
            float angle = Vector3.SignedAngle(localTargetPosition, Vector3.up, Vector3.forward);
            angle = Mathf.Clamp(angle, -MAX_ANGLE, MAX_ANGLE) / MAX_ANGLE;
            return -angle;
        }
        private void ActionFindNewAttackTarget()
        {
            if (m_FindNewTargetTimer.IsFinished)
            {
                m_SelectedTargert = FindNearestDestructibleTarget();
                m_FindNewTargetTimer.Restart();
                
            }
        }
        private void ActionFire()
        {
            if(m_SelectedTargert != null)
            {
                if (m_FireTimer.IsFinished)
                {
                    m_Ship.Fire(TurretMode.Primary);
                    m_FireTimer.Restart();
                }
            }
        }


        private DestructibleBase FindNearestDestructibleTarget()
        {
            float maxDist = float.MaxValue;

            DestructibleBase potentialTrget = null;

            foreach(var v in Destructible.AllDestructibles)
            {
                //if (v == null || v.gameObject == null) continue;
                if (v.GetComponent<SpaceShip>() == m_Ship) continue;
                if (v.TeamId == Destructible.TeamIdNetural) continue;
                if (v.TeamId == m_Ship.TeamId) continue;
               

                float dist = Vector2.Distance(m_Ship.transform.position, v.transform.position);
                if(dist < maxDist)
                {
                    maxDist = dist;
                    potentialTrget = v;
                }
            }
            return potentialTrget;
        }

        #region Timer
        private void InitTimer()
        {
            m_RandomizeDirectionTimer = new Common.Timer(m_RandomSelectMovePointTime);
            m_FireTimer = new Common.Timer(m_ShootDelay);
            m_FindNewTargetTimer = new(m_FindNewTargetTime);
        }

        private void UpdateTimers()
        {
            m_RandomizeDirectionTimer.RemoveTime(Time.deltaTime);
            m_FireTimer.RemoveTime(Time.deltaTime);
            m_FindNewTargetTimer.RemoveTime(Time.deltaTime);
        }

        public void SetPatrolBehaviour(AIPointPatrol point)
        {
            m_AIBehaviour = AIBehaviour.Patrol;
            m_PointPatrol = point;
        }
        #endregion
    }
}
