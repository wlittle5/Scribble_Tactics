using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattlePlayerAnimator : MonoBehaviour
{
    [SerializeField] float delayAttackBySeconds = 1f;
    [SerializeField] float delayBattleEndBySeconds = 1f;
    [SerializeField] float volume = 1f;

    private Animator animator;

    private const string IS_ATTACKING = "IsAttacking";

    private void Awake()
    {
        animator = GetComponent<Animator>(); 
    }

    private void OnEnable()
    {
        EventManager.Instance.OnBattleNotebookInPosition += EventManager_OnBattleNotebookInPosition;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnBattleNotebookInPosition -= EventManager_OnBattleNotebookInPosition;
    }

    private void EventManager_OnBattleNotebookInPosition(object sender, EventArgs e)
    {
        Invoke("StartAttackAnimation", delayAttackBySeconds);
    }

    private void StartAttackAnimation()
    {
        animator.SetBool(IS_ATTACKING, true);
    }

    private void SwordDrawn()
    {
        EventManager.Instance.KnightAttack_1UnsheatheSword(new EventManager.OnKnightAttackArgs
        {
            player = this,
            volume = volume
        });
    }

    private void Attack_1Hit()
    {
        EventManager.Instance.KnightAttack_1Hit(new EventManager.OnKnightAttackArgs
        {
            player = this,
            volume = volume
        });

        EventManager.Instance.PlayerStandardHit();
    }

    private void BattleAnimationDone()
    {
        animator.SetBool(IS_ATTACKING, false);
        Invoke("TriggerBattleFinishEvent", delayBattleEndBySeconds);
    }

    private void TriggerBattleFinishEvent()
    {
        EventManager.Instance.BattleFinish();

    }

}
