using _Members.KDH.Scripts.CoreLib;
using Unity.Cinemachine;
using UnityEngine;

public class CameraShakeFeedback : AbstractFeedback
{
    [SerializeField] private CinemachineImpulseSource impulse;

    public override void CreateFeedback()
    {
        impulse.GenerateImpulse();
    }

    public override void StopFeedback()
    {
        throw new System.NotImplementedException();
    }
}
