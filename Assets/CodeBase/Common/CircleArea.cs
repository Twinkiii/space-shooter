using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;


namespace Common
{
    public class CircleArea : MonoBehaviour
    {
        [SerializeField] private float m_Radius;
        public float Radius => m_Radius;

        public Vector2 GetRandomInsideZone()
        {
            return ((Vector2) transform.position + (Vector2) UnityEngine.Random.insideUnitSphere * m_Radius);
        }

#if UNITY_EDITOR
        Color gizmosCol = new Color(0, 1, 0, 0.3f);
        private void OnDrawGizmosSelected()
        {
            Handles.color = gizmosCol;
            Handles.DrawSolidDisc(transform.position, transform.forward, m_Radius);
        }
#endif
    }
}
