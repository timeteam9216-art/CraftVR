using UnityEngine;

/// <summary>
/// Small starter palette. Hook the Select methods to UI buttons or XR UI events.
/// Assign one prefab for each block type in the Inspector.
/// </summary>
public class CraftVRBlockPalette : MonoBehaviour
{
    [SerializeField] private CraftVRBlockBuilder blockBuilder;
    [SerializeField] private GameObject grassPrefab;
    [SerializeField] private GameObject dirtPrefab;
    [SerializeField] private GameObject stonePrefab;
    [SerializeField] private GameObject woodPrefab;
    [SerializeField] private GameObject glassPrefab;

    public void SelectGrass() => Select(grassPrefab);
    public void SelectDirt() => Select(dirtPrefab);
    public void SelectStone() => Select(stonePrefab);
    public void SelectWood() => Select(woodPrefab);
    public void SelectGlass() => Select(glassPrefab);

    private void Select(GameObject prefab)
    {
        if (blockBuilder == null || prefab == null)
        {
            Debug.LogWarning("CraftVR: Assign the block builder and selected block prefab.");
            return;
        }

        blockBuilder.SetBlockPrefab(prefab);
    }
}
