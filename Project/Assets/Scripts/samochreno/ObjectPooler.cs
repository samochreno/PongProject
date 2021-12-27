using UnityEngine;
using System.Collections.Generic;
using System;

namespace samochreno
{
    /// <summary>
    /// Very basic implementation of a GameObject pooler.
    /// </summary>
    public class ObjectPooler : MonoBehaviour
    {
        public static ObjectPooler Singleton { get; private set; }

        public static bool Exists { get => Singleton != null; }

        private class Pool
        {
            public Pool(GameObject t_prefab) => prefab = t_prefab;

            public readonly GameObject prefab;
            private Queue<GameObject> instances = new Queue<GameObject>();

            public GameObject GetFromPool(bool t_doReturnActive, Transform t_parent)
            {
                if (instances.Count > 0)
                {
                    var instance = instances.Dequeue();

                    if (t_doReturnActive)
                        instance.SetActive(true);

                    instance.transform.SetParent(t_parent);
                    return instance;
                }
                else
                {
                    var newInstance = Instantiate(prefab, t_parent);

                    if (!t_doReturnActive)
                        newInstance.SetActive(false);

                    return newInstance;
                }
            }

            public void ReturnToPool(GameObject t_object)
            {
                if (instances.Contains(t_object))
                    return;

                instances.Enqueue(t_object);
                t_object.transform.SetParent(Singleton.transform);
                t_object.SetActive(false);
            }

            public void Preload(int t_count)
            {
                for (int i = 0; i < t_count; i += 1)
                {
                    var newInstance = Instantiate(prefab, Singleton.transform);
                    instances.Enqueue(newInstance);
                    newInstance.SetActive(false);
                }
            }
        }

        [SerializeField] private GameObject[] objectList;
        private Dictionary<string, Pool> pools = new Dictionary<string, Pool>();

        private void Awake()
        {
            if (Singleton == null)
                Singleton = this;
            else
                DestroyImmediate(this.gameObject);

            var objectListCount = objectList.Length;

            for (int i = 0; i < objectListCount; i += 1)
                pools.Add(objectList[i].name, new Pool(objectList[i]));
        }

        /// <summary>
        /// Gets a GameObject from the according pool.
        /// </summary>
        public static GameObject Get(string t_pool) => Singleton.pools[t_pool].GetFromPool(true, null);

        /// <summary>
        /// Gets a GameObject from the according pool with the active status from the input bool.
        /// </summary>
        public static GameObject Get(string t_pool, bool t_doReturnActive) => Singleton.pools[t_pool].GetFromPool(t_doReturnActive, null);

        /// <summary>
        /// Gets a GameObject from the according pool and makes it a child of the input transform.
        /// </summary>
        public static GameObject Get(string t_pool, Transform t_parent) => Singleton.pools[t_pool].GetFromPool(true, t_parent);

        /// <summary>
        /// Gets a GameObject from the according pool with the active status from the input bool and makes it a child of the input transform.
        /// </summary>
        public static GameObject Get(string t_pool, bool t_doReturnActive, Transform t_parent) => Singleton.pools[t_pool].GetFromPool(t_doReturnActive, t_parent);

        /// <summary>
        /// Returns a GameObject to the according pool.
        /// </summary>
        public static void Return(string t_pool, GameObject t_object) => Singleton.pools[t_pool].ReturnToPool(t_object);

        /// <summary>
        /// Instantiates the according type of GameObjects but leaves them loaded in the pool so they can be accessed without instantiating.
        /// </summary>
        public static void Preload(string t_pool, int t_count) => Singleton.pools[t_pool].Preload(t_count);

        /// <summary>
        /// Returns base prefab.
        /// </summary>
        public static GameObject GetPrefab(string t_pool) => Singleton.pools[t_pool].prefab;
    }
}