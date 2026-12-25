// SPT 5.0 port test doubles: the minimum of Il2CppInterop the ported ORBIT helpers compile against. Harness game
// doubles are plain managed objects, so they never derive from Il2CppObjectBase and Same.Ref falls back to
// ReferenceEquals, exactly as on 4.1.
using System;
using System.Collections;
using System.Collections.Generic;

namespace Il2CppInterop.Runtime.InteropTypes
{
    public class Il2CppObjectBase
    {
        public IntPtr Pointer { get; set; }
        public T TryCast<T>() where T : class => this as T;
        public T Cast<T>() where T : class => (T)(object)this;
    }
}

namespace Il2CppInterop.Runtime.InteropTypes.Arrays
{
    public class Il2CppArrayBase<T> : IEnumerable<T>
    {
        protected readonly T[] Items;
        public Il2CppArrayBase(T[] items) => Items = items ?? Array.Empty<T>();
        public int Length => Items.Length;
        public T this[int index] { get => Items[index]; set => Items[index] = value; }
        public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)Items).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => Items.GetEnumerator();
    }

    public class Il2CppStructArray<T> : Il2CppArrayBase<T> where T : struct
    {
        public Il2CppStructArray(T[] items) : base(items) { }
        public Il2CppStructArray(long size) : base(new T[size]) { }
        public static implicit operator Il2CppStructArray<T>(T[] items) => new(items);
        public static implicit operator T[](Il2CppStructArray<T> array) => array?.Items;
    }

    public class Il2CppReferenceArray<T> : Il2CppArrayBase<T> where T : class
    {
        public Il2CppReferenceArray(T[] items) : base(items) { }
        public Il2CppReferenceArray(long size) : base(new T[size]) { }
        public static implicit operator Il2CppReferenceArray<T>(T[] items) => new(items);
        public static implicit operator T[](Il2CppReferenceArray<T> array) => array?.Items;
    }
}
