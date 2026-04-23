using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class ScoreText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_Text;

        private int lastNumScore;
        private void Update()
        {
            int numScore = Player.Instance.Score;
            if (numScore != lastNumScore)
            {
                m_Text.text = "Score:" + numScore.ToString();
                lastNumScore = numScore;
            }

        }
    }
}
