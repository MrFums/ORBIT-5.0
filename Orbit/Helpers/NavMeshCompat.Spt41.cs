using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Helpers;

// Unity's own calls. They're dead on 5.0 (NavMeshCompat.Spt5.cs).
internal static class NavMeshCompat
{
    public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask)
        => NavMesh.Raycast(sourcePosition, targetPosition, out hit, areaMask);

    public static int GetCornersNonAlloc(NavMeshPath path, Vector3[] buffer) => path.GetCornersNonAlloc(buffer);
}
