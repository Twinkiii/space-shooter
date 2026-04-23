using SpaceShooter;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Common
{
    public class Telleport : MonoBehaviour
    {
        [SerializeField] Telleport m_Telleport;
        [SerializeField] SpaceShip m_TargetShip;
        private bool isTeleported;
        public void SetTargetShip(SpaceShip ship) => m_TargetShip = ship;

        private void Awake()
        {
            isTeleported = false;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (isTeleported || m_TargetShip == null) return;

            m_TargetShip.transform.position = m_Telleport.transform.position;
            m_Telleport.isTeleported = true;
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            isTeleported = false;
        }

    }
}
