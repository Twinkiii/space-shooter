using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShooter
{
    public class LevelSelectionPanel : MonoBehaviour
    {
        [SerializeField] private LevelSelectionButton m_LevelButtonPrefab;
        [SerializeField] private Transform m_Parrent;


        private void Start()
        {
            LevelProperties[] levelsProperties = LevelSequencesController.Instance.LevelSequences.LevelProperties;

            for(int i = 0; i < levelsProperties.Length; i++)
            {
                LevelSelectionButton levelSelectionButton = Instantiate(m_LevelButtonPrefab);
                levelSelectionButton.SetLevelPropertis(levelsProperties[i]);
                levelSelectionButton.transform.SetParent(m_Parrent);
            }
        }

       
    }
}
