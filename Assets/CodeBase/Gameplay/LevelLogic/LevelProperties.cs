using UnityEngine;

namespace SpaceShooter
{
    [System.Serializable]
    public class LevelProperties 
    {
        [SerializeField] private string m_Title;
        [SerializeField] private string m_LevelName;
        [SerializeField] private Sprite m_PreviewImage;

        public string Title => m_Title;
        public string LevelName => m_LevelName;
        public Sprite PreviewImage => m_PreviewImage;
    }
}
