using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Helpers
{
    // The harness has its own NavMesh.
    internal static class NavMeshCompat
    {
        public static bool Raycast(Vector3 from, Vector3 to, out NavMeshHit hit, int areaMask) => NavMesh.Raycast(from, to, out hit, areaMask);
    }
}
