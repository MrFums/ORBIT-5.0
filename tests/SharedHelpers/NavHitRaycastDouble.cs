using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Helpers { internal static class NavMeshCompat { public static bool Raycast(Vector3 from, Vector3 to, out NavHit hit, int mask) => NavMesh.Raycast(from, to, out hit, mask); } }
