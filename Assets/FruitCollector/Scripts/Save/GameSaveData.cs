using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public float playerPositionX;
    public float playerPositionY;
    public float playerPositionZ;
    public float totalPlayTime;
    public string lastSaveDate;

    public List<InventorySlot> playerInventory = new List<InventorySlot>();
    public List<ChestSaveData> chestsData = new List<ChestSaveData>();
    public List<FruitItemData> fruitsOnGround = new List<FruitItemData>();

    public GameSaveData() { }
}

[Serializable]
public class ChestSaveData
{
    public string chestId;
    public List<InventorySlot> slots = new List<InventorySlot>();

    public ChestSaveData() { }

    public ChestSaveData(string id, List<InventorySlot> s)
    {
        chestId = id;
        slots = s;
    }
}

[Serializable]
public class FruitItemData
{
    public string fruitId;
    public float posX;
    public float posY;
    public float posZ;

    public FruitItemData() { }

    public FruitItemData(string id, float x, float y, float z)
    {
        fruitId = id;
        posX = x;
        posY = y;
        posZ = z;
    }
}
