using UnityEngine;

public class PlayerFreeLookState : PlayerBaseState
{
    private readonly int FreeLookSpeedHash = Animator.StringToHash("FreeLookSpeed");
    private readonly int FreeLookBlendTreeHash = Animator.StringToHash("FreeLookBlendTree");
    private const float AnimatorDampTime = 0.1f;
    public PlayerFreeLookState(PlayerStateMachine stateMachine) : base(stateMachine)
    {

    }

    public override void Enter()
    {
        stateMachine.Animator.Play(FreeLookBlendTreeHash);
        stateMachine.InputReader.TargetEvent += OnTarget;

    }
    public override void Tick(float deltaTime)
    {
        Vector3 movement = CalculateMovement();

        stateMachine.CharacterController.Move(movement * Time.deltaTime * stateMachine.FreeLookMovementSpeed);
        if(movement.magnitude == 0)
        {
            stateMachine.Animator.SetFloat(FreeLookSpeedHash, 0, AnimatorDampTime, deltaTime);
            return;

        }
        stateMachine.Animator.SetFloat(FreeLookSpeedHash, 1, AnimatorDampTime, deltaTime);
        FaceMovementDirection(movement);
    }
    public override void Exit()
    {

        stateMachine.InputReader.TargetEvent -= OnTarget;

    }


    private Vector3 CalculateMovement()
    {
        Vector3 forwardDir = stateMachine.CameraMainTransform.forward;
        Vector3 rightDir = stateMachine.CameraMainTransform.right;
        forwardDir.y = rightDir.y = 0;



        return forwardDir * stateMachine.InputReader.MovementValue.y + rightDir * stateMachine.InputReader.MovementValue.x;
    }
    private void FaceMovementDirection(Vector3 movement)
    {
        stateMachine.transform.rotation = Quaternion.Slerp(stateMachine.transform.rotation, Quaternion.LookRotation(movement), stateMachine.RotatiionSlerpValue * Time.deltaTime);

    }


    private void OnTarget()
    {
        if(!stateMachine.Targeter.SelectTarget()) { return; }

        stateMachine.SwitchState(new PlayerTargetingState(stateMachine));

    }

}
