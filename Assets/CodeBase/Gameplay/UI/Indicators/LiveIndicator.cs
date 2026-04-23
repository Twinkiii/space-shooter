
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class LiveIndicator : MonoBehaviour
    {
        [SerializeField] private Text m_Text;
        [SerializeField] private Image m_Icon;

        private int lastLives;

        private void Start()
        {
            m_Icon.sprite = Player.Instance.ActiveShip.PreviewImage;
        }

        private void Update()
        {
            int lives = Player.Instance.NumLives;
            if (lives != lastLives)
            {
                m_Text.text = lives.ToString();
                lastLives = lives;
            }

        }
    }
}
