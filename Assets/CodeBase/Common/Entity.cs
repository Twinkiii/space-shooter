using System.Collections;
using System.Collections.Generic;
using UnityEngine;



namespace Common
{
    /// <summary>
    /// Базовый класс всех интерактивных игровых обьектов на сцене.
    /// </summary>
    public abstract class Entity : MonoBehaviour
    {
        /// <summary>
        /// Название обьекта для пользователя.
        /// </summary>
        [SerializeField] private string m_Nickname;
        public string Nickname => m_Nickname;
    }
}
