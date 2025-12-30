using System.Collections.Generic;
using UnityEngine;

namespace Assets.ThatLevel
{
    /// <summary>
    /// Can trigger n diem poin
    /// </summary>
    public class Map3Configuration : MapConfiguration
    {
        public List<TriggerPoint> TriggeredPoint;

        private void Start()
        {
            foreach (var triggerPoint in TriggeredPoint)
            {
                triggerPoint.OnTriggerEnter.AddListener(OnTriggerEnterPoint);
            }
        }

        private void OnTriggerEnterPoint(Collider2D collider, TriggerPoint trigger)
        {
            if (collider.tag == "Player")
            {
                trigger.IsTriggered = true;
            }
        }

        public override bool IsValidEndgame()
        {
            foreach (var triggerPoint in TriggeredPoint)
            {
                if (triggerPoint.IsTriggered == false) 
                    return false;
            }

            return true;
        }
    }
}
