using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common;

namespace SpaceShooter
{
    public class Destructible : DestructibleBase
    {
        public const int TeamIdNetural = 0;
        [SerializeField] private int m_TeamId;
        public int TeamId => m_TeamId;

        [SerializeField] private int m_ScoreValue;
        public int ScoreValue => m_ScoreValue;
        protected static HashSet<Destructible> m_AllDestructibles;

        public static IReadOnlyCollection<Destructible> AllDestructibles => m_AllDestructibles;

        protected virtual void OnEnable()
        {
            if (m_AllDestructibles == null)
                m_AllDestructibles = new HashSet<Destructible>();

            m_AllDestructibles.Add(this);
        }
        protected override void OnDestroy()
        {
            m_AllDestructibles.Remove(this);
        }

    }
}
