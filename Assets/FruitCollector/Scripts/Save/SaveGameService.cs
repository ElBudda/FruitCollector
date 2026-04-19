using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public sealed class SaveGameService : MonoBehaviour
{
    public bool useXML = false;

    [Header("Referencias de la escena")]
    public Transform playerTransform;
    public PlayerInventory playerInventory;

    [Header("Referencias para instanciar frutas")]
    public MonoBehaviour fruitSelectorBehaviour;
    public MonoBehaviour fruitFactoryBehaviour;

    private string savePathJSON;
    private string backupPathJSON;
    private string savePathXML;
    private string backupPathXML;

    private float accumulatedTime = 0f;

    // Interfaces para usar la fábrica
    private IFruitSelector selector;
    private IFruitFactory factory;

    private void Awake()
    {
        savePathJSON = Path.Combine(Application.persistentDataPath, "saveData.json");
        backupPathJSON = Path.Combine(Application.persistentDataPath, "saveData_backup.json");
        savePathXML = Path.Combine(Application.persistentDataPath, "saveData.xml");
        backupPathXML = Path.Combine(Application.persistentDataPath, "saveData_backup.xml");

        // Obtenemos las interfaces de los scripts pasados por inspector
        if (fruitSelectorBehaviour != null) selector = fruitSelectorBehaviour as IFruitSelector;
        if (fruitFactoryBehaviour != null) factory = fruitFactoryBehaviour as IFruitFactory;
    }

    private void Start()
    {
        LoadGame();
    }

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        if (playerTransform != null)
        {
            data.playerPositionX = playerTransform.position.x;
            data.playerPositionY = playerTransform.position.y;
            data.playerPositionZ = playerTransform.position.z;
        }

        data.lastSaveDate = DateTime.Now.ToString("O");
        data.totalPlayTime = accumulatedTime + Time.realtimeSinceStartup;

        if (playerInventory != null)
        {
            data.playerInventory = new List<InventorySlot>(playerInventory.slots);
        }

        foreach (Chest chest in FindObjectsByType<Chest>(FindObjectsSortMode.None))
        {
            data.chestsData.Add(new ChestSaveData(chest.ChestId, new List<InventorySlot>(chest.slots)));
        }

        foreach (var mono in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (mono is IPickable fruit)
            {
                data.fruitsOnGround.Add(new FruitItemData(fruit.Id, mono.transform.position.x, mono.transform.position.y, mono.transform.position.z));
            }
        }

        if (useXML) SaveXML(data);
        else SaveJSON(data);

        Debug.Log($"Partida Guardada en {(useXML ? "XML" : "JSON")}");
    }

    public void LoadGame()
    {
        string path = useXML ? savePathXML : savePathJSON;
        string backup = useXML ? backupPathXML : backupPathJSON;

        if (!File.Exists(path))
        {
            Debug.Log("Primera sesión. Valores por defecto.");
            if (playerTransform != null) playerTransform.position = new Vector3(0, -2, 0);
            if (playerInventory != null) playerInventory.slots.Clear();
            foreach (Chest chest in FindObjectsByType<Chest>(FindObjectsSortMode.None)) chest.slots.Clear();
            return;
        }

        try
        {
            GameSaveData data = useXML ? LoadXML(path) : LoadJSON(path);
            ApplyData(data);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Archivo principal corrupto. Intentando cargar backup... Error: " + e.Message);
            if (File.Exists(backup))
            {
                try
                {
                    GameSaveData backupData = useXML ? LoadXML(backup) : LoadJSON(backup);
                    ApplyData(backupData);
                }
                catch { Debug.LogError("El backup también está corrupto."); }
            }
        }
    }

    private void SaveJSON(GameSaveData data)
    {
        if (File.Exists(savePathJSON)) File.Copy(savePathJSON, backupPathJSON, true);
        File.WriteAllText(savePathJSON, JsonUtility.ToJson(data, true));
    }

    private GameSaveData LoadJSON(string path)
    {
        return JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
    }

    private void SaveXML(GameSaveData data)
    {
        if (File.Exists(savePathXML)) File.Copy(savePathXML, backupPathXML, true);
        XmlSerializer serializer = new XmlSerializer(typeof(GameSaveData));
        using (StreamWriter writer = new StreamWriter(savePathXML))
        {
            serializer.Serialize(writer, data);
        }
    }

    private GameSaveData LoadXML(string path)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(GameSaveData));
        using (StreamReader reader = new StreamReader(path))
        {
            return (GameSaveData)serializer.Deserialize(reader);
        }
    }

    private void ApplyData(GameSaveData data)
    {
        if (playerTransform != null)
        {
            playerTransform.position = new Vector3(data.playerPositionX, data.playerPositionY, data.playerPositionZ);
        }

        if (playerInventory != null)
        {
            playerInventory.slots = new List<InventorySlot>(data.playerInventory);
        }

        Chest[] chestsInScene = FindObjectsByType<Chest>(FindObjectsSortMode.None);
        foreach (ChestSaveData savedChest in data.chestsData)
        {
            foreach (Chest sceneChest in chestsInScene)
            {
                if (sceneChest.ChestId == savedChest.chestId)
                {
                    sceneChest.slots = new List<InventorySlot>(savedChest.slots);
                    break;
                }
            }
        }

        accumulatedTime = data.totalPlayTime;
        TimeSpan playTime = TimeSpan.FromSeconds(accumulatedTime);
        Debug.Log($"Tiempo total de juego: {playTime.Hours} horas y {playTime.Minutes} minutos");

        if (!string.IsNullOrEmpty(data.lastSaveDate))
        {
            DateTime lastSave = DateTime.Parse(data.lastSaveDate);
            TimeSpan timeSinceLast = DateTime.Now - lastSave;
            Debug.Log($"Hace {timeSinceLast.Days} días, {timeSinceLast.Hours} horas y {timeSinceLast.Minutes} minutos desde tu última sesión de juego");
        }

        foreach (var mono in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (mono is IPickable) Destroy(mono.gameObject);
        }

        if (selector != null && factory != null)
        {
            if (selector != null && factory != null)
            {
                FruitSelector concreteSelector = selector as FruitSelector;

                if (concreteSelector != null)
                {
                    foreach (FruitItemData fruitData in data.fruitsOnGround)
                    {
                        FruitData actualData = concreteSelector.GetFruitDataById(fruitData.fruitId);

                        if (actualData != null)
                        {
                            Vector3 position = new Vector3(fruitData.posX, fruitData.posY, fruitData.posZ);
                            factory.Create(actualData, position, Quaternion.identity);
                        }
                    }
                }
            }
        }
    }
}