using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace SpaceShooter
{
    public class LevelSequencesController : SingletonBase<LevelSequencesController>
    {
        public LevelSequences LevelSequences;

        public bool CurrentLevelIsLast()
        {
            string sceneName = SceneManager.GetActiveScene().name;

            string lastLevelSceneName = LevelSequences.LevelProperties[LevelSequences.LevelProperties.Length - 1].LevelName;
            return lastLevelSceneName == sceneName;
            
        }

        public LevelProperties GetCurrentLoadedLevel()
        {
            string sceneName = SceneManager.GetActiveScene().name;

            for(int i = 0; i < LevelSequences.LevelProperties.Length; i++)
            {
                if (LevelSequences.LevelProperties[i].LevelName == sceneName)
                    return LevelSequences.LevelProperties[i];
            }
            Debug.LogError("Level properties not found!");
            return null;
        }

        public LevelProperties GetNextLevelProperties(LevelProperties levelProperties)
        {
            for(int i = 0; i < LevelSequences.LevelProperties.Length; i++)
            {
                if (LevelSequences.LevelProperties[i].LevelName == levelProperties.LevelName)
                {
                    if (i < LevelSequences.LevelProperties.Length - 1) 
                        return LevelSequences.LevelProperties[i + 1];
                }
            }
            Debug.LogError("Level properties is last!");
            return null;
        }
    }
}

