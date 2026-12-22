using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First Creative Mode interaction prototype.
/// Aim the configured controller forward, press Place to add a grid-snapped block,
/// and press Remove while aiming at a CraftVR-placed block to remove it.
/// </summary>
public class CraftVRBlockBuilder : MonoBehaviour
{
    [Header("Controller and actions")]
    [SerializeField] private Transform controllerRayOrigin;
    [SerializeField] private InputActionReference placeAction;
    [SerializeField] private InputActionReference removeAction;

    [Header("Block settings")]
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private LayerMask buildableLayers = ~0;
    [SerializeField, Min(0.5f)] private float rayDistance = 6f;
    [SerializeField, Min(0.05f)] private float gridSize = 0.5f;

    /// <summary>Changes the prefab used by the next placement action.</summary>
    public void SetBlockPrefab(GameObject prefab)
    {
        if (prefab != null)
            blockPrefab = prefab;
    }

    private void OnEnable()
    {
        placeAction?.action?.Enable();
        removeAction?.action?.Enable();
    }

    private void OnDisable()
    {
        placeAction?.action?.Disable();
        removeAction?.action?.Disable();
    }

    private void Update()
    {
        if (controllerRayOrigin == null)
            return;

        if (placeAction?.action != null && placeAction.action.WasPressedThisFrame())
            TryPlaceBlock();

        if (removeAction?.action != null && removeAction.action.WasPressedThisFrame())
            TryRemoveBlock();
    }

    private bool TryGetTarget(out RaycastHit hit)
    {
        var ray = new Ray(controllerRayOrigin.position, controllerRayOrigin.forward);
        return Physics.Raycast(ray, out hit, rayDistance, buildableLayers, QueryTriggerInteraction.Ignore);
    }

    private void TryPlaceBlock()
    {
        if (blockPrefab == null || !TryGetTarget(out RaycastHit hit))
            return;

        Vector3 target = hit.point + hit.normal * (gridSize * 0.5f);
        Vector3 snapped = new Vector3(
            Mathf.Round(target.x / gridSize) * gridSize,
            Mathf.Round(target.y / gridSize) * gridSize,
            Mathf.Round(target.z / gridSize) * gridSize
        );

        GameObject placed = Instantiate(blockPrefab, snapped, Quaternion.identity);
        if (placed.GetComponent<CraftVRPlacedBlock>() == null)
            placed.AddComponent<CraftVRPlacedBlock>();
    }

    private void TryRemoveBlock()
    {
        if (!TryGetTarget(out RaycastHit hit))
            return;

        CraftVRPlacedBlock placedBlock = hit.collider.GetComponentInParent<CraftVRPlacedBlock>();
        if (placedBlock != null)
            Destroy(placedBlock.gameObject);
    }
}
