using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.ThatLevel
{
    public abstract class MapConfiguration : MonoBehaviour
    {
        public abstract bool IsValidEndgame();
    }
}
