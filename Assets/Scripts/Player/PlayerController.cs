using UnityEngine;
using UnityEngine.Scripting;

[System.Serializable]
public class PlayerData 
{
    public int Level;
    public float Health;
    public float Stamina;

    [Preserve]
    public PlayerData(int level, float health, float stamina)
    {
        Level = level;
        Health = health;
        Stamina = stamina;
    }

    public PlayerData()
    {

    }
}

public class PlayerController : MonoBehaviour
{
    public PlayerData PlayerData {get; private set;} = new PlayerData()
    {
        Level = 1,
        Health = 100f,
        Stamina = 100f        
    };

    private void Start()
    {
        // Example of saving player data
        Files.SaveLoad.Save(Application.persistentDataPath, "playerData.json", PlayerData);

        // Example of loading player data
        if (Files.SaveLoad.TryLoad(Application.persistentDataPath, "playerData.json", out PlayerData? loadedData))
        {
            PlayerData = loadedData;
            Debug.Log($"Loaded Player Data: Level {PlayerData.Level}, Health {PlayerData.Health}, Stamina {PlayerData.Stamina}");
        }
        else
        {
            Debug.LogWarning("Failed to load player data.");
        }
    }
}
