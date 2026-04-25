using System;
using UnityEngine;

namespace Core.Pool
{
    [Serializable]
    public class PoolData
    {
        public string id;
        public GameObject prefab;
        public int initialSize = 10;

        public GameObject Spawn(Vector3 position, Quaternion rotation, Transform parent)
        {
            GameObject instance = UnityEngine.Object.Instantiate(prefab, position, rotation, parent);
            return instance;
        }
    }
}
