using UnityEngine;

public abstract class PlayerBaseState : State
{
    protected PlayerStateMachine stateMachine;
    private float verticalVelocity;
    public PlayerBaseState(PlayerStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    protected void Move(Vector3 motion, float deltaTime)
    {
        verticalVelocity = stateMachine.ForceReciever.verticalVelocity;
        stateMachine.CharacterController.Move((motion + Vector3.up * verticalVelocity) * deltaTime);
    }

}
