using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace SpaceShooter
{
    public class DisplayingTextOfPoints : MonoBehaviour
    {
        private LevelCompletionScore Score;
        [SerializeField] private Text Text;

        private void Start()
        {
            Score = FindObjectOfType<LevelCompletionScore>();

            if (Score != null)
            {
                Text.text = "*Score " + Score.Score.ToString() + " points";
            }
            else
            {
                Debug.LogError("LevelCompletionScore not found!");
            }

        }

    }
}
