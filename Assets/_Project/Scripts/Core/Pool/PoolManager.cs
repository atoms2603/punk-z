using Core.Utilities;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Pool
{
    public class PoolManager : MonoSingleton<PoolManager>
    {
        [SerializeField] private List<PoolData> poolCollection;

        public static GameObject Spawn(string id, Vector3 position, Quaternion quaternion, Transform parent)
        {
            var poolData = Instance.poolCollection.Find(x => x.id == id);
            if(poolData == null)
            {
                Debug.LogError($"[PoolManager] No PoolData found with id: {id}");
                return null;
            }

            return poolData.Spawn(position, quaternion, parent);
        }

        public static void Despawn(GameObject gameObject)
        {
            Destroy(gameObject);
        }
    }
}
