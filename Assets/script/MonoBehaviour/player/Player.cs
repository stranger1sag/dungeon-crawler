using UnityEngine;
public class PlayerBlackboard : Blackboard
{
    public float health = 100f;
    public float damage = 20f;
    public float speed = 5f;
    public Animator animator;
    public HurtBox hurtBox;
    public HitBox hitBox;
}
public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;
    public FSM fsm;
    public PlayerBlackboard bb;

    void Awake()
    {
        bb = new PlayerBlackboard
        {
            animator = animator
        };
        fsm = new FSM(bb);
        
        //创建状态实例并添加到fsm中
        fsm.AddState(PlayerStateType.Idle, new IdleState(fsm));
        fsm.AddState(PlayerStateType.Move, new MoveState(fsm));
        fsm.AddState(PlayerStateType.Attack, new AttackState(fsm));
        fsm.AddState(PlayerStateType.TakeDamage, new TakeDamageState(fsm));
        fsm.AddState(PlayerStateType.Death, new DeathState(fsm));

        bb.hitBox = GetComponentInChildren<HitBox>();
        bb.hurtBox = GetComponentInChildren<HurtBox>();
        bb.hurtBox.Init(bb.health, "EnemyHitBox");
        bb.hitBox.Init(bb.damage, "EnemyHurtBox");
    }
    void Start()
    {
        //初始化状态并添加到fsm中
        fsm.SwitchToState(PlayerStateType.Idle);
    }
    void Update()
    {
        //受击状态动画0.25后可以播放攻击动画
        
        if (Input.GetMouseButtonDown(0)&&fsm.IsCurrentState(PlayerStateType.Attack)==false)
        {
            fsm.SwitchToState(PlayerStateType.Attack);
        }
        fsm.OnUpdate();
    }
    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        if (x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }else if (x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        rb.velocity = new Vector2(x, y) * (fsm.IsCurrentState(PlayerStateType.Attack) ? bb.speed * 0.5f : bb.speed);
    }
}
