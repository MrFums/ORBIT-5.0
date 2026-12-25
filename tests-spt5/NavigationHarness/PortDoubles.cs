// SPT 5.0 port contract changes, kept to the harness's 4.1 meaning.
using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Entities
{
    // 5.0: ExfiltrationPoint.OnItemTransferred takes the player id; 4.1 passed the profile id.
    public partial class Player { public string PlayerId => ProfileId; }
}

namespace Orbit.Helpers
{
    // 5.0: NavMesh.Raycast's icall is dead on IL2CPP; the harness's NavMesh double keeps Unity's contract.
    internal static class NavMeshCompat
    {
        public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask)
            => NavMesh.Raycast(sourcePosition, targetPosition, out hit, areaMask);
    }

    // 5.0: links use the raid navmesh's agent type; the harness has one navmesh, agent type 0.
    internal static class NavAgent
    {
        internal static int Type => 0;
    }
}
