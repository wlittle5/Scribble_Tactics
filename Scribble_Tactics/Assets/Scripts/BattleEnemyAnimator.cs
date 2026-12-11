using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BattleEnemyAnimator : MonoBehaviour
{
    private Animator animator;

    private const string IS_HIT_STANDARD = "IsHitStandard";

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        EventManager.Instance.OnPlayerStandardHit += EventManager_OnPlayerStandardHit;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnPlayerStandardHit -= EventManager_OnPlayerStandardHit;
    }

    private void EventManager_OnPlayerStandardHit (object sender, EventArgs args)
    {
        SetBool(IS_HIT_STANDARD, true);
    }

    private void SetBool(string boolname, bool condition)
    {
        animator.SetBool(boolname, condition);
    }

    private void StandardDamageAnimationDone()
    {
        animator.SetBool(IS_HIT_STANDARD, false);
    }

    private void PlayDamageNoise()
    {
        EventManager.Instance.EnemyDamaged(new EventManager.OnEnemyDamagedArgs { enemy = this });
    }

}
