using SpaceShooter;
using TMPro;
using UnityEngine;

public class EndGameTrigger : MonoBehaviour
{
    [SerializeField] private GameObject m_text;
    [SerializeField] private GameObject m_Target;
    [SerializeField] private FollowCamera m_CamController;
    [SerializeField] private ShipInputController m_MovementController;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        m_text.SetActive(true);
        m_CamController.SetTarget(m_Target.transform);
        m_MovementController.enabled = false;
    }
}
