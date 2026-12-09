using System;
using UnityEngine;

namespace _TevLib.Extension.Particle
{
    [Serializable]
    public struct ParticleDirSetting
    {
        public const string DirTypeVar = "ParticleDirType";
        
        [field:SerializeField] public ParticleDirType ParticleDirType { get; private set; }
        [field: SerializeField] public float Multi { get; private set; }
    }
}