using UnityEngine;

/// <summary>Marker for the intended player spawn location in the workshop.</summary>
public class CraftVRSpawnPoint : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.25f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward);
    }
}
