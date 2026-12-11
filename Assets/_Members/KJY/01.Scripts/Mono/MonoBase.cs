using System;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Mono
{
    public abstract class MonoBase<T> : MonoBehaviour
    {
        [field:SerializeField] protected T Compo { get; private set; }
    }
}