using System.Collections.Generic;
using UnityEngine;

namespace BuildEditor
{
    public class BuildManager : MonoBehaviour
    {
        #region Singleton

        private static BuildManager _instance;

        public static BuildManager GetInstance()
        {
            return _instance;
        }

        #endregion Singleton

        public List<Storage> InventoryList = new List<Storage>();

        public List<LevelObject> InSceneLevelObjects = new List<LevelObject>();

        private ResourceManager resourceManager;
        private FinancialManager financialManager;
        private SessionManagement sessionManagement;

        public void ResetInventory()
        {
            var tmp = new List<LevelObject>();
            InSceneLevelObjects.ForEach(o => tmp.Add(o));
            tmp.ForEach(SellObject);
            tmp.Clear();

            InSceneLevelObjects.Clear();
            InventoryList.Clear();

            sessionManagement.RequestToSave();
        }

        public void SellObject(LevelObject obj)
        {
            RemoveFromInventory(Storage.Type.LevelObject, obj.GridPositionX, obj.GridPositionZ);
            InSceneLevelObjects.Remove(obj);

            var price = resourceManager.GetObjectPrice(obj.Id);
            financialManager.Sell(price);

            Destroy(obj.gameObject);
            sessionManagement.RequestToSave();
        }

        public void PurchaseObject(LevelObject obj)
        {
            var price = resourceManager.GetObjectPrice(obj.Id);
            financialManager.Purchase(price);

            AddToInventory(Storage.Type.LevelObject, obj.Id, obj.GridPositionX, obj.GridPositionZ, obj.AppliedRotations);
            InSceneLevelObjects.Add(obj);

            sessionManagement.RequestToSave();
        }

        public void PurchaseMaterial(string id, int gridPositionX, int gridPositionZ)
        {
            var price = resourceManager.GetMaterialPrice(id);
            financialManager.Purchase(price);

            AddToInventory(Storage.Type.Material, id, gridPositionX, gridPositionZ);

            sessionManagement.RequestToSave();
        }

        public void MoveObject(LevelObject obj, GridTile oldTile)
        {
            RemoveFromInventory(Storage.Type.LevelObject, oldTile.GridPositionX, oldTile.GridPositionZ);
            AddToInventory(Storage.Type.LevelObject, obj.Id, obj.GridPositionX, obj.GridPositionZ, obj.AppliedRotations);
            sessionManagement.RequestToSave();
        }

        public bool HasEnoughBudgetForObject(string id)
        {
            var price = resourceManager.GetObjectBase(id).Price;
            return financialManager.HasEnoughBudget(price);
        }

        public bool HasEnoughBudgetForMaterial(string id)
        {
            var price = resourceManager.GetMaterialBase(id).Price;
            return financialManager.HasEnoughBudget(price);
        }

        private void AddToInventory(Storage.Type type, string id, int gridPositionX, int gridPositionZ, int rotations = 0)
        {
            InventoryList.Add(new Storage(type, id, gridPositionX, gridPositionZ, rotations));
        }

        private void RemoveFromInventory(Storage.Type type, int gridPositionX, int gridPositionZ)
        {
            var objectToRemove = InventoryList.Find
            (
            so => so.ObjectType == type
                  && so.GridPositionX == gridPositionX
                  && so.GridPositionZ == gridPositionZ
            );

            InventoryList.Remove(objectToRemove);
        }

        #region UnityEvents

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            financialManager = FinancialManager.GetInstance();
            resourceManager = ResourceManager.GetInstance();
            sessionManagement = SessionManagement.GetInstance();
        }

        #endregion UnityEvents
    }
}