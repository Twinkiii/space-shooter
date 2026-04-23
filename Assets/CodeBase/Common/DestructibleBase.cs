using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


namespace Common
{
    /// <summary>
    /// Уничтожаемый обьект на сцене. То что может иметь хит поинты.
    /// </summary>
    public abstract class DestructibleBase : Entity 
    {
        #region Properties
        /// <summary>
        /// Обьект игнорирует повреждения.
        /// </summary>
        [SerializeField] protected bool indestructible;
        public bool IsIndestructible => indestructible;

        /// <summary>
        /// Стартовое кол-во хитпоинтов.
        /// </summary>
        [SerializeField] public int maxHitPoints;

        /// <summary>
        /// Текущие хитпоинты.
        /// </summary>
        private int currentHitPoints;
        public int HitPoints => currentHitPoints;
        #endregion

        #region Unity Events

        protected virtual void Awake()
        {
            transform.SetParent(null);
        }
        protected virtual void Start()
        {
            currentHitPoints = maxHitPoints;

            
        }
        #endregion

        #region Public API

        /// <summary>
        /// Применение дамага у обьекту.
        /// </summary>
        /// <param name="damage"> Урон наносимый обьекту.</param>
        public void ApplyDamage(int damage)
        {
            if (indestructible == true) return;

            currentHitPoints -= damage;

            if (currentHitPoints <= 0) OnDie();
        }
        #endregion

        /// <summary>
        /// Переопределяемое событие уничтожения обьекта, когда хит поинты ниже нуля
        /// </summary>
        protected virtual void OnDie()
        {
            Vector3 deathPosition = transform.position;
            Destroy(gameObject);
            m_EventOnDeath?.Invoke(deathPosition);
        }

        [SerializeField] private UnityEvent<Vector3> m_EventOnDeath;
        public UnityEvent<Vector3> EventOnDeath => m_EventOnDeath;

        


        protected virtual void OnDestroy()
        {
        }
    }
}
