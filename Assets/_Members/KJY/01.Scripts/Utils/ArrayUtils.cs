using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.KJY._01.Scripts.Utils
{
    public static class ArrayUtils
    {
        public static bool TryGetRandom<T>(this T[] arr, out T result)
        {
            result = default;
            if (arr.Length == 0)
                return false;
            result = arr[Random.Range(0, arr.Length)];
            return true;
        }
    }
}