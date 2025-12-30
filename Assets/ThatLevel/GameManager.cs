using System.Collections.Generic;
using UnityEngine;

namespace Assets.ThatLevel
{
    public class GameManager : MonoBehaviour
    {
        public Player player;
        public MapConfiguration currentMap;
        public int currentMaplevel;
        public List<MapConfiguration> mapPrefab;
        public float WidthMap;

        private void Start()
        {
            SetupNextMap(0);
        }

        private void SetupNextMap(int mapLevel)
        {
            currentMaplevel = mapLevel;
            currentMap = Instantiate(mapPrefab[mapLevel], Vector3.right * WidthMap * mapLevel, Quaternion.identity);
            Camera.main.transform.position = new Vector3(currentMap.transform.position.x, currentMap.transform.position.y, -10);
        }

        private void Update()
        {
            if (currentMap != null)
            {
                if (currentMap.IsValidEndgame())
                {
                    SetupNextMap(currentMaplevel + 1);
                }
            }
        }
    }
}
