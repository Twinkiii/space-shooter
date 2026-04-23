using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class HitpointBar : MonoBehaviour
    {
        [SerializeField] private Image m_Image;

        private float lastHitPoints;
        private void Update()
        {
            float hitPoints = ((float)Player.Instance.ActiveShip.HitPoints / (float)Player.Instance.ActiveShip.maxHitPoints);
            if (hitPoints != lastHitPoints)
            {
                m_Image.fillAmount = hitPoints;
                lastHitPoints = hitPoints;
            }
        }
    }
}
