public class PlayerTargetingState : PlayerBaseState
{
    public PlayerTargetingState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        stateMachine.InputReader.TargetEvent += OnCancel;

    }
    public override void Tick(float deltaTime)
    {
    }
    public override void Exit()
    {
        stateMachine.InputReader.TargetEvent -= OnCancel;

    }
    //aaaaaaaaaaaaaaaaaaaaa
    private void OnCancel()
    {
        stateMachine.SwitchState(new PlayerFreeLookState(stateMachine));
    }

}
