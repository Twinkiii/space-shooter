using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShooter {
    public class ProjectServices : MonoBehaviour
    {
        [SerializeField] private LevelSequencesController m_levelSequneces;

        private void Awake()
        {
            m_levelSequneces.Init();
        }
    }
}
