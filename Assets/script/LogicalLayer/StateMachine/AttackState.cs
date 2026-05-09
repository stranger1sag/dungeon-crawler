using UnityEngine;

public class AttackState : IState
{
    private FSM fsm;
    private PlayerBlackboard bb;
    public AttackState(FSM fsm)
    {
        this.fsm = fsm;
        this.bb = fsm.bb as PlayerBlackboard;
    }
    public void OnEnter()
    {
        //进入Attack状态的逻辑
        Debug.Log("Entering Attack State");
        bb.animator.SetBool("IsAttack", true);
    }
    public void OnExit()
    {
        //退出Attack状态的逻辑
        Debug.Log("Exiting Attack State");
        bb.animator.SetBool("IsAttack", false);
    }
    public void OnUpdate()
    {
        //Attack状态的更新逻辑
        //例如：检测攻击结束，切换到Idle状态
        AnimatorStateInfo stateInfo = bb.animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("attack") && stateInfo.normalizedTime >= 1.0f)
        {
            fsm.SwitchToState(PlayerStateType.Idle);
        }
    }
}