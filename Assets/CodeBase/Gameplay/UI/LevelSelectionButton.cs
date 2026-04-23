using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class LevelSelectionButton : MonoBehaviour
    {
        [SerializeField] private Text m_LevelTitle;
        [SerializeField] private Image m_PreviesImages;

        private LevelProperties m_LevelProperties;

        public void SetLevelPropertis(LevelProperties levelProperties)
        {
            m_LevelProperties = levelProperties;

            m_PreviesImages.sprite = m_LevelProperties.PreviewImage;
            m_LevelTitle.text = m_LevelProperties.Title;
        }

        public void LoadLevel()
        {
            SceneManager.LoadScene(m_LevelProperties.LevelName);
        }
    }
}
