using UnityEngine;

public class TakeDamageState : IState
{
    private FSM fsm;
    private PlayerBlackboard bb;
    public TakeDamageState(FSM fsm)
    {
        this.fsm = fsm;
        bb = fsm.bb as PlayerBlackboard;
    }
    public void OnEnter()
    {
        bb.animator.SetBool("take_damage", true);
        if (bb.hurtBox.Health <= 0)
        {
            fsm.SwitchToState(PlayerStateType.Death);
        }
    }

    public void OnExit()
    {
        bb.animator.SetBool("take_damage", false);
    }

    public void OnUpdate()
    {
        AnimatorStateInfo stateInfo = bb.animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("take_damage") && stateInfo.normalizedTime >= 1.0f)
        {
            fsm.SwitchToState(PlayerStateType.Idle);
        }
    }
}