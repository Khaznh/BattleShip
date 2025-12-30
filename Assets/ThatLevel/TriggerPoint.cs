using UnityEngine;
using UnityEngine.Events;

namespace Assets.ThatLevel
{
    /// <summary>
    ///  khi player di vao trrigger box collider
    /// </summary>
    public class TriggerPoint : MonoBehaviour
    {
        public bool IsTriggered;
        public UnityEvent<Collider2D, TriggerPoint> OnTriggerEnter;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            OnTriggerEnter.Invoke(collision, this);
        }
    }
}
