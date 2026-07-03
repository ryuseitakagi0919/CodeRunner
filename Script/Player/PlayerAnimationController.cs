using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    Animator anim;

    static readonly int RunHash = Animator.StringToHash("Run");
    static readonly int JumpHash = Animator.StringToHash("Jump");
    static readonly int SlideTrigHash = Animator.StringToHash("Slide");

    bool run;
    bool jump;

    void Awake()
    {
        anim = GetComponent<Animator>();

        // 初期値を明示（好みで）
        Apply();
    }

    /// <summary>走りアニメのON/OFF（JumpがtrueならJumpが優先される想定）</summary>
    public void SetRun(bool isRunning)
    {
        if (run == isRunning) return;
        run = isRunning;
        anim.SetBool(RunHash, run);
    }

    /// <summary>ジャンプアニメのON/OFF</summary>
    public void SetJump(bool isJumping)
    {
        if (jump == isJumping) return;
        jump = isJumping;
        anim.SetBool(JumpHash, jump);
    }

    public void PlaySlide() => anim.SetTrigger(SlideTrigHash);

    /// <summary>強制的にIdleへ（Run/Jumpを両方false）</summary>
    public void ForceIdle()
    {
        run = false;
        jump = false;
        Apply();
    }

    /// <summary>強制的にRunへ（Run=true, Jump=false）</summary>
    public void ForceRun()
    {
        run = true;
        jump = false;
        Apply();
    }

    void Apply()
    {
        anim.SetBool(RunHash, run);
        anim.SetBool(JumpHash, jump);
    }
}
