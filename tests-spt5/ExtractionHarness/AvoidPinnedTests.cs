using System;
using System.Reflection;
using Orbit.Entities;
using Orbit.Navigation;
using Orbit.Systems;
using UnityEngine;
using UnityEngine.AI;
// SPT 5.0 [2026-12-10, Streets sweep raid]: a scav boxed in beside a sniper tarp (its own avoided place). The NavMesh runs
// under the tarp, so a far waypoint "reached" through it must not mark the bot as not stranded.
static class AvoidPinnedTests
{
    internal static void Run(Action<bool,string> check)
    {
        var reach=typeof(MovementSystem).GetMethod("OriginReachesFarWaypoint",BindingFlags.Instance|BindingFlags.NonPublic);
        check(reach!=null,"OriginReachesFarWaypoint exists");
        Time.time=100f;
        NavMesh.Sampler=(p,r)=>p;
        var far=new Waypoint(9001,WaypointCategory.Synthetic,"far",new(60,0,0),1f,new(),new(),null);
        WaypointSystem.NearForTest.Clear();WaypointSystem.NearForTest.Add(far);
        NavMesh.Route=(a,b,path)=>{path.corners=new[]{a,b};path.status=NavMeshPathStatus.PathComplete;return true;};
        try
        {
            var movement=new MovementSystem();
            var open=new Agent{Position=new(0,0,0)};
            check((bool)reach.Invoke(movement,new object[]{open}),"a spot with a clear complete route to a far waypoint is not stranded");
            var pinned=new Agent{Position=new(0,0,0)};
            pinned.Stuck.Recovery.Avoid.Add(new(3,0,0));
            check(!(bool)reach.Invoke(movement,new object[]{pinned}),"a far route through the bot's own avoided place does not count as a way out");
            check(!pinned.Stuck.IdleRescueNotStranded,"the boxed-in bot stays eligible for the idle rescue");
            var aside=new Agent{Position=new(0,0,0)};
            aside.Stuck.Recovery.Avoid.Add(new(3,0,5));
            check((bool)reach.Invoke(movement,new object[]{aside}),"an avoided place off the route does not block the far route");
        }
        finally
        {
            WaypointSystem.NearForTest.Clear();NavMesh.Route=null;NavMesh.Sampler=null;
        }
    }
}
