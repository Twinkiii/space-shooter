using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpaceShooter
{
    public class LevelAppearanceTeleporter : MonoBehaviour
    {
        [SerializeField] GameObject VisualModel;
        [SerializeField] LevelCompletionScore score;

        private void Update()
        {
            if (Player.Instance.Score >= score.Score)
            {
                VisualModel.SetActive(true);
            }
        }
    }
}
