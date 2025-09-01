using UnityEngine;
using System.IO;
using Cinemachine;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
//using UnityEditor.Overlays;
public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;
    private HotbarController hotbarController;
    private Chest[] chests;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitalizeComponents();
        LoadGame();
    }
    private void InitalizeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "save.json");
        inventoryController = FindObjectOfType<InventoryController>();
        hotbarController = FindObjectOfType<HotbarController>();
        chests = FindObjectsOfType<Chest>();
    }
    // Update is called once per frame
    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = FindObjectOfType<CinemachineConfiner>().m_BoundingShape2D.gameObject.name,
            inventorySaveData = inventoryController.GetInventoryItems(),
            hotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestsState()
        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }
    private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();
        foreach(Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID,
                isOpened = chest.IsOpened
            };
            chestStates.Add(chestSaveData);
        }
        return chestStates;
    }
    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;
            FindObjectOfType<CinemachineConfiner>().m_BoundingShape2D = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();
            inventoryController.SetInventoryItems(saveData.inventorySaveData);//sets inventory items based on save data
            hotbarController.SetHotbarItems(saveData.hotbarSaveData);
            LoadChestsStates(saveData.chestSaveData);
        }
        else
        {

            inventoryController.SetInventoryItems(new List<InventorySaveData>());//on a new save, you have no items so we pass in a new list
            hotbarController.SetHotbarItems(new List<InventorySaveData>());
            SaveGame();
        }
    }
    private void LoadChestsStates(List<ChestSaveData> chestStates)
    {
        foreach(Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.ChestID);//find the chest with the same id
            if (chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);//set the chest state as opened/not
            }
        }
    }
}
