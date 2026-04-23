using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using Common;



namespace SpaceShooter
{
    public class ShipInputController : MonoBehaviour
    {
        public enum ControlMode
        {
            Mobile,
            Keyboard
        }

    

        private SpaceShip m_TargetShip;
        private VirtualGamePad m_VirtualGamePad;

        public void SetTargetShip(SpaceShip ship) => m_TargetShip = ship; 

        [SerializeField] private ControlMode m_ControlMode = ControlMode.Mobile;

        public void Construct(VirtualGamePad virtualGamePad)
        {
            m_VirtualGamePad = virtualGamePad;
        }

        private void Start()
        {
            
  
            if (m_ControlMode == ControlMode.Keyboard)
            {
                m_VirtualGamePad.VirtualJoystick.gameObject.SetActive(false);
                m_VirtualGamePad.MobileFirePrimary.gameObject.SetActive(false);
                m_VirtualGamePad.MobileFireSecondary.gameObject.SetActive(false);
            }
            else
            {
                m_VirtualGamePad.VirtualJoystick.gameObject.SetActive(true);
                m_VirtualGamePad.MobileFirePrimary.gameObject.SetActive(true);
                m_VirtualGamePad.MobileFireSecondary.gameObject.SetActive(true);

            }
        }

        private void Update()
        {
            if (m_TargetShip == null) return;

            DetectActiveControlMethod();

            if (m_ControlMode == ControlMode.Keyboard) ControlKeyboard();

            if (m_ControlMode == ControlMode.Mobile) ControlMobile();
            


        }



        private void DetectActiveControlMethod()
        {
            
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))

                m_ControlMode = ControlMode.Keyboard;
           
            if (Input.GetMouseButtonDown(0))
            {
                m_ControlMode = ControlMode.Mobile;
            }
        }


        private void ControlMobile()
        {
            var dir = m_VirtualGamePad.VirtualJoystick.Value;
            var dot = Vector2.Dot(dir, m_TargetShip.transform.up);
            var dot2 = Vector2.Dot(dir, m_TargetShip.transform.right);

            if (m_VirtualGamePad.MobileFirePrimary.IsHold)
            {
                m_TargetShip.Fire(TurretMode.Primary);
            }
            if (m_VirtualGamePad.MobileFireSecondary.IsHold)
            {
                m_TargetShip.Fire(TurretMode.Secondary);
            }

            m_TargetShip.ThrustControl = Mathf.Max(0, dot);
            m_TargetShip.TorqueControl = -dot2;
        }
        private void ControlKeyboard()
        {
            float thrust = 0;
            float torque = 0;

            if (Input.GetKey(KeyCode.UpArrow)) thrust = 1.0f;
            if (Input.GetKey(KeyCode.DownArrow)) thrust = -1.0f;
            if (Input.GetKey(KeyCode.RightArrow)) torque = -1.0f;
            if (Input.GetKey(KeyCode.LeftArrow)) torque = 1.0f;

            if (Input.GetKey(KeyCode.Space)) { m_TargetShip.Fire(TurretMode.Primary); }
            if (Input.GetKey(KeyCode.X)) { m_TargetShip.Fire(TurretMode.Secondary); }
            if (Input.GetKey(KeyCode.C)) { m_TargetShip.Fire(TurretMode.Mine); }

            m_TargetShip.ThrustControl = thrust;
            m_TargetShip.TorqueControl = torque;
        }


    }
}
