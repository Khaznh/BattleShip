
using System;

namespace Assets.ThatLevel
{
    /// <summary>
    /// Nguoi choi phai bam vao nut tren man hinh
    /// </summary>

    public class Map2Configuration : MapConfiguration
    {
        private bool IsPassed;
        
        public void OnButtonClickked()
        {
            IsPassed = true;
        }

        public override bool IsValidEndgame()
        {
            return IsPassed;
        }
    }
}
