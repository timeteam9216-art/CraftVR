using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Saves and loads CraftVR-placed blocks as JSON in the app's persistent data folder.
/// Register each placeable prefab with a stable key before saving/loading.
/// </summary>
public class CraftVRWorldSaveSystem : MonoBehaviour
{
    [System.Serializable]
    public class PrefabEntry
    {
        public string key;
        public GameObject prefab;
    }

    [SerializeField] private List<PrefabEntry> prefabs = new List<PrefabEntry>();
    [SerializeField] private string saveFileName = "creative-world.json";

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    public void SaveWorld()
    {
        var data = new CraftVRWorldSaveData();

        foreach (CraftVRPlacedBlock block in FindObjectsByType<CraftVRPlacedBlock>(FindObjectsSortMode.None))
        {
            if (block == null) continue;

            string key = FindKeyForBlock(block.gameObject);
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("CraftVR: Skipping a placed block with no registered prefab key.");
                continue;
            }

            data.blocks.Add(new CraftVRBlockSaveRecord
            {
                prefabKey = key,
                position = block.transform.position,
                rotation = block.transform.rotation,
                scale = block.transform.localScale
            });
        }

        File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        Debug.Log("CraftVR: Saved " + data.blocks.Count + " blocks to " + SavePath);
    }

    public void LoadWorld()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("CraftVR: No saved world found yet.");
            return;
        }

        CraftVRWorldSaveData data = JsonUtility.FromJson<CraftVRWorldSaveData>(File.ReadAllText(SavePath));
        if (data == null || data.blocks == null)
        {
            Debug.LogError("CraftVR: Save file could not be read.");
            return;
        }

        foreach (CraftVRPlacedBlock oldBlock in FindObjectsByType<CraftVRPlacedBlock>(FindObjectsSortMode.None))
            if (oldBlock != null) Destroy(oldBlock.gameObject);

        foreach (CraftVRBlockSaveRecord record in data.blocks)
        {
            GameObject prefab = FindPrefab(record.prefabKey);
            if (prefab == null) continue;

            GameObject instance = Instantiate(prefab, record.position, record.rotation);
            instance.transform.localScale = record.scale;
            if (instance.GetComponent<CraftVRPlacedBlock>() == null)
                instance.AddComponent<CraftVRPlacedBlock>();
        }

        Debug.Log("CraftVR: Loaded " + data.blocks.Count + " block records.");
    }

    private string FindKeyForBlock(GameObject instance)
    {
        foreach (PrefabEntry entry in prefabs)
            if (entry != null && entry.prefab != null && entry.prefab.name == instance.name.Replace("(Clone)", "").Trim())
                return entry.key;
        return null;
    }

    private GameObject FindPrefab(string key)
    {
        foreach (PrefabEntry entry in prefabs)
            if (entry != null && entry.key == key) return entry.prefab;
        return null;
    }
}
