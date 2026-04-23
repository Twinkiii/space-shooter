using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace SpaceShooter
{
    public class LevelController : SingletonBase<LevelController>
    {
        private const string MainMenuSceneName = "main_menu";

        public event UnityAction LevelPassed;
        public event UnityAction LevelLost;

        private LevelSequencesController m_levelSequencesController;
        private LevelProperties m_CurrentLevelProperties;

        [SerializeField] private LevelCondition[] m_Conditions;
        private bool m_LevelIsCompleted = false;




        private float m_LevelTime;
        public float LevelTime => m_LevelTime;

        private void Start()
        {
            m_LevelTime = 0;
            Time.timeScale = 1.0f;

            m_levelSequencesController = LevelSequencesController.Instance;
            m_CurrentLevelProperties = m_levelSequencesController.GetCurrentLoadedLevel();
        }

        private void Update()
        {
            if(m_LevelIsCompleted == false)
            {
                m_LevelTime += Time.deltaTime;
                CheckLevelConditions();
            }
            

            if (Player.Instance.NumLives == 0)
                Lose();
        }

        private void CheckLevelConditions()
        {
            if (m_LevelIsCompleted) return ;

            int numCompleted = 0;

            foreach (var condition in m_Conditions)
            {
                if (condition.isCompleted)
                    numCompleted++;
            }
            if (numCompleted == m_Conditions.Length)
            {
                m_LevelIsCompleted = true;
                Pass();
            }
        }

        private void Lose()
        {
            LevelLost?.Invoke();
            Time.timeScale = 0;
        }

        private void Pass()
        {
            LevelPassed?.Invoke();
            Time.timeScale = 0;
        }

        public void LoadNextLevel()
        {
            

            if (LevelSequencesController.Instance.CurrentLevelIsLast() == false)
            {
                string nextLevelSceneName = m_levelSequencesController.GetNextLevelProperties(m_levelSequencesController.GetCurrentLoadedLevel()).LevelName;
                SceneManager.LoadScene(nextLevelSceneName);
            }
            else
                SceneManager.LoadScene(MainMenuSceneName);
        }

        public void RestartLevel()
        {
            SceneManager.LoadScene(m_CurrentLevelProperties.LevelName);
        }
    }
}

