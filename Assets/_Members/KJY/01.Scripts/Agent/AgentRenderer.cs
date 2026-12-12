using System;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent
{
    public class AgentRenderer : MonoModule
    {
        public Animator Animator { get; private set; }

        private void Awake()
        {
            Animator = GetComponent<Animator>();
        }

        public void RenderClip(int hashValue)
        {
            Animator.Play(hashValue,0,0);
        }

        public void RenderClipIfNotPlaying(int hashValue)
        {
            if (Animator.GetCurrentAnimatorStateInfo(0).shortNameHash != hashValue)
                RenderClip(hashValue);
        }
    }
}