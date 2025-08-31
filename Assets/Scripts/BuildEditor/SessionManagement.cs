using BuildEditor;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class SessionManagement : MonoBehaviour
{
    #region Singleton

    private static SessionManagement _instance;

    public static SessionManagement GetInstance()
    {
        return _instance;
    }

    #endregion Singleton

    public bool AutoSave = true;
    public string StorageFilePath = "BuildEditorStorage.bin";

    private readonly UnityEvent gridLoadedEvent = new UnityEvent();
    private Creator creator;
    private GridBase gridBase;
    private BuildManager buildManager;
    private bool somethingChanged;

    public void SubscribeToGridLoadedEvent(UnityAction callback)
    {
        gridLoadedEvent.AddListener(callback);
    }

    public void RequestToSave()
    {
        somethingChanged = true;
    }

    private void Save()
    {
        somethingChanged = false;
        Serializer.Save(StorageFilePath, buildManager.InventoryList);
    }

    private IEnumerator Load()
    {
        yield return 0;

        var corruptFile = false;

        buildManager.InventoryList = Serializer.Load<List<Storage>>(StorageFilePath);
        foreach (var so in buildManager.InventoryList)
        {
            if (so.ObjectType == Storage.Type.LevelObject)
            {
                var tile = gridBase.GetTile(so.GridPositionX, so.GridPositionZ);
                var obj = creator.CreateLevelObject(so.Id, tile, so.Rotations);

                // SanityCheck
                var tiles = gridBase.GetTilesUsedByObject(obj);
                if (tiles.Any(t => !t.IsEmpty()))
                {
                    corruptFile = true;
                    obj.Destroy();
                    break;
                }

                creator.PlaceObject(obj);
                buildManager.InSceneLevelObjects.Add(obj);
            }
            else if (so.ObjectType == Storage.Type.Material)
            {
                var tile = gridBase.GetTile(so.GridPositionX, so.GridPositionZ);
                creator.PlaceMaterial(tile, so.Id);
            }
        }

        if (corruptFile)
        {
            Debug.Log("CORRUPT FILE");
            creator.ClearScene();
        }

        gridLoadedEvent.Invoke();
    }

    #region UnityEvents

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        creator = Creator.GetInstance();
        gridBase = GridBase.GetInstance();
        buildManager = BuildManager.GetInstance();
        StartCoroutine(Load()); // we need to wait till all singletons are initialized
    }

    private void Update()
    {
        if (AutoSave && somethingChanged)
        {
            Save();
        }
    }

    #endregion UnityEvents
}