using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class Targeter : MonoBehaviour
{
    public List<Target> targets = new List<Target>();
    public Target CurrentTarget { get; private set; }
    [SerializeField] private CinemachineTargetGroup cinemachineTargetGroup;
    private void OnTriggerEnter(Collider other)
    {
        Target target = other.GetComponent<Target>();
        if(target != null)
        {
            targets.Add(target);
            target.OnDestroyed += RemoveTarget;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Target target = other.GetComponent<Target>();
        if(target != null)
        {

            RemoveTarget(target);
            target.OnDestroyed -= RemoveTarget;

        }
    }
    public bool SelectTarget()
    {
        if(targets.Count == 0) { return false; }
        CurrentTarget = targets[0];
        cinemachineTargetGroup.AddMember(CurrentTarget.transform, 1f, 2f);
        return true;
    }
    public void Cancel()
    {
        if(CurrentTarget == null) { return; }
        cinemachineTargetGroup.RemoveMember(CurrentTarget.transform);
        CurrentTarget = null;
    }

    private void RemoveTarget(Target target)
    {
        if(CurrentTarget == target)
        {
            cinemachineTargetGroup.RemoveMember(CurrentTarget.transform);
            CurrentTarget = null;

        }
        targets.Remove(target);
    }
}
