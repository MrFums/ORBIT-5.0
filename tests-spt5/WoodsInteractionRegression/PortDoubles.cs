// SPT 5.0 port: ORBIT calls NavMeshCompat.Raycast because NavMesh.Raycast's icall is dead on the IL2CPP build.
// The harness's NavMesh double keeps Unity's contract, so the stand-in forwards to it (the 4.1 call).
using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Helpers
{
    internal static class NavMeshCompat
    {
        public static bool Raycast(Vector3 sourcePosition, Vector3 targetPosition, out NavMeshHit hit, int areaMask)
            => NavMesh.Raycast(sourcePosition, targetPosition, out hit, areaMask);
    }
}

// SPT 5.0 [2026-12-10]: ExfilArrival asks MultiStepAccess about the ZB-013 approach-point arrival.
// No Woods exit here is a conditional multi-step exit.
namespace Orbit.Systems
{
    internal static class MultiStepAccess
    {
        internal static bool IsConditional(EFT.Interactive.ExfiltrationPoint exit) => false;
    }
}
