// SPT 5.0 port test doubles: SPTushonka's patch base and attributes (4.1 harnesses used SPT.Reflection's).
using System;
using System.Reflection;

namespace SPTushonka.Reflection.Patching
{
    public abstract class ModulePatch
    {
        protected abstract MethodBase GetTargetMethod();
        public MethodBase TargetForTests() => GetTargetMethod();
        // A harness that drives real Harmony patches sets this (SPTushonka patches prefix/postfix on Enable).
        public static Action<ModulePatch> OnEnable;
        public void Enable() => OnEnable?.Invoke(this);
        public void Disable() { }
    }

    [AttributeUsage(AttributeTargets.Method)] public sealed class PatchPrefixAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public sealed class PatchPostfixAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public sealed class PatchTranspilerAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public sealed class PatchFinalizerAttribute : Attribute { }
}
