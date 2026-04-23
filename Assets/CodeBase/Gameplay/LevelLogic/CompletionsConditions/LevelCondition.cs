using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShooter
{
    public abstract class LevelCondition : MonoBehaviour
    {
        public abstract bool isCompleted { get; }
    }
}
