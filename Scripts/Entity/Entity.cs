using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public Animator anim { get; private set; }
    public Rigidbody2D rg { get; private set; }

    public Entity_Stats stats { get; private set; }
    protected StateMachine stateMachine;

    [Title("是否面朝右"), BoxGroup("移动信息")]
    public bool faceRight = true;

    public Action OnFlipped;

    //面朝的方向
    public int faceDir { get; private set; } = 1;

    [Title("射线向下检测的距离"), BoxGroup("碰撞器信息")]
    [SerializeField] private float groundCheckDistance = 1.1f;

    [Title("射线左右检测墙体的距离"), BoxGroup("碰撞器信息")]
    [SerializeField] private float wallCheckDistance = .35f;

    [Title("射线向下检测的层级"), BoxGroup("碰撞器信息")]
    public LayerMask whatIsGround;

    [Title("上下检测到地面"), BoxGroup("碰撞器信息")]
    public bool groundDetected { get; private set; }

    [Title("左右检测到地面"), BoxGroup("碰撞器信息")]
    public bool wallDetected { get; private set; }

    [Title("向下检测地面点位"), BoxGroup("碰撞器信息")]
    public Transform groundCheck;

    [Title("上方检测点位"), BoxGroup("碰撞器信息")]
    public Transform primaryWallCheck;

    [Title("下方检测点位"), BoxGroup("碰撞器信息")]
    public Transform secondaryWallCheck;

    public bool isKnock { get; private set; }
    private Coroutine knockBackCo;
    private Coroutine slowDownCo;

    [ShowInInspector]
    public float activeSlowMultiplier { get; private set; } = 1f;

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rg = GetComponent<Rigidbody2D>();
        stats = GetComponent<Entity_Stats>();
        stateMachine = new StateMachine();
        faceRight = true;
        faceDir = 1;
    }

    protected virtual void Start()
    {
    }

    protected virtual void Update()
    {
        HandleCollisionDetection();
        stateMachine.UpdateActiveState();
    }

    public void ReceiveKnockBack(Vector2 knockBack, float duration)
    {
        if (knockBackCo != null)
        {
            StopCoroutine(knockBackCo);
        }
        knockBackCo = StartCoroutine(KnockBackCo(knockBack, duration));
    }

    private IEnumerator KnockBackCo(Vector2 knockBack, float duration)
    {
        isKnock = true;
        rg.linearVelocity = knockBack;
        yield return new WaitForSeconds(duration);
        rg.linearVelocity = Vector2.zero;
        isKnock = false;
    }

    public virtual void EntityDeath()
    {
    }

    public virtual void StopSlowDown()
    {
        slowDownCo = null;
        activeSlowMultiplier = 1f;
        anim.speed = 1f;
    }

    public virtual void SlowDownEntity(float duration, float slowMultiplier, bool canOverrideSlowEffect = false)
    {
        if (slowDownCo != null)
        {
            if (canOverrideSlowEffect)//此处影响寒冷效果是否影响领域效果
            {
                StopCoroutine(slowDownCo);
            }
            else
            {
                return;
            }
        }
        slowDownCo = StartCoroutine(SlowDownEntityCo(duration, slowMultiplier));
    }

    protected virtual IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        activeSlowMultiplier = 1 - slowMultiplier;
        anim.speed *= activeSlowMultiplier;
        yield return new WaitForSeconds(duration);
        StopSlowDown();
    }

    //作为打断当前动作的函数使用
    public void CallAnimationTrigger()
    {
        stateMachine.currentState.CallAnimationTrigger();
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnock) return;
        rg.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }

    public void HandleFlip(float xVelocity)
    {
        if (xVelocity > 0 && faceRight == false)
        {
            Flip();
        }
        else if (xVelocity < 0 && faceRight)
        {
            Flip();
        }
    }

    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        faceRight = !faceRight;
        faceDir *= -1;
        OnFlipped?.Invoke();
    }

    private void HandleCollisionDetection()
    {
        groundDetected = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
        if (secondaryWallCheck != null)
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * faceDir, wallCheckDistance, whatIsGround) &&
           Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * faceDir, wallCheckDistance, whatIsGround);
        }
        else
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * faceDir, wallCheckDistance, whatIsGround);
        }
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + new Vector3(0, -groundCheckDistance, 0));
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(faceDir * wallCheckDistance, 0));
        if (secondaryWallCheck != null)
            Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(faceDir * wallCheckDistance, 0));
    }
}