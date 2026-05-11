using UnityEngine;
using UnityEngine.InputSystem;

public class Controls : MonoBehaviour
{
    private Animator _animator;

    private static readonly int IsIdle = Animator.StringToHash("Idle");
    private static readonly int IsRunning = Animator.StringToHash("Run");
    private static readonly int IsAttacking = Animator.StringToHash("Attack");
    private static readonly int IsHurt = Animator.StringToHash("Hurt");
    private static readonly int IsJumping = Animator.StringToHash("Jump");


    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        Movement();
    }

    private void Movement() 
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        bool iPressed = kb.eKey.wasPressedThisFrame;
        bool rPressed = kb.rKey.wasPressedThisFrame;
        bool spacePressed = kb.spaceKey.wasPressedThisFrame;
        bool aPressed = kb.aKey.wasPressedThisFrame;
        bool hPressed = kb.hKey.wasPressedThisFrame;

        if (iPressed) 
        {
            _animator.SetTrigger("Idle");
        }
        if (rPressed)
        {
            _animator.SetTrigger("Run");
        }
        if (spacePressed)
        {
            _animator.SetTrigger("Jump");
        }
        if (aPressed)
        {
            _animator.SetTrigger("Attack");
        }
        if (hPressed)
        {
            _animator.SetTrigger("Hurt");
        }
    }
}
