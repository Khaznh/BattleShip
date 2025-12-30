using UnityEngine;

namespace Assets.ThatLevel
{
    /// <summary>
    /// Map 1. ko can lam gi di qua se den
    /// </summary>
    public class Map1Configuration : MapConfiguration
    {
        private bool IsPassed;
        public void OnPlayerEnterWallGate(Collider2D colldier, TriggerPoint trigger)
        {
            if (colldier.tag == "Player")
            {
                IsPassed = true;
            }
        }
        public override bool IsValidEndgame()
        {
            return IsPassed;
        }
    }
}
