using System;
using System.Collections.Generic;
using UnityEngine;

namespace BuildEditor
{
    public class ResourceManager : MonoBehaviour
    {
        #region Singleton

        private static ResourceManager _instance;

        public static ResourceManager GetInstance()
        {
            return _instance;
        }

        #endregion Singleton

        public List<GameObjectBase> GameObjects = new List<GameObjectBase>();

        public List<GameMaterialBase> Materials = new List<GameMaterialBase>();

        public GameObjectBase GetObjectBase(string id)
        {
            return GameObjects.Find(e => e.Id.Equals(id));
        }

        public GameMaterialBase GetMaterialBase(string id)
        {
            return Materials.Find(e => e.Id.Equals(id));
        }

        public int GetObjectPrice(string id)
        {
            return GetObjectBase(id).Price;
        }

        public int GetMaterialPrice(string id)
        {
            return GetMaterialBase(id).Price;
        }

        public Material GetMaterial(string id)
        {
            return GetMaterialBase(id).Material;
        }

        [Serializable]
        public class GameObjectBase
        {
            public string Id;
            public GameObject Prefab;
            public int Price;
        }

        [Serializable]
        public class GameMaterialBase
        {
            public string Id;
            public Material Material;
            public int Price;
        }

        #region UnityEvents

        private void Awake()
        {
            _instance = this;
        }

        #endregion UnityEvents
    }
}