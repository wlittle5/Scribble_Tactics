using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    //------ Singleton ------
    public static EventManager Instance { get; private set; }
    void Awake()
    {
        Instance = this;
    }

    //------ Event for Checking What Was Clicked ------
    public event EventHandler<OnMouseClickedEventArgs> OnMouseClicked;
    public class OnMouseClickedEventArgs : EventArgs
    {
        public RaycastHit objectClicked;
        public bool isPlayer;
        public bool isWithinRange;
        public bool isWithinBounds;
        public bool isEnemy;
    }

    //------ Player and Enemy Events ------
    public event EventHandler<OnPlayerSelectArgs> OnPlayerSelect;
    public class OnPlayerSelectArgs : EventArgs
    {
        public Player player;
        public bool isSelected;
    }

    public event EventHandler<OnBattleInitiateArgs> OnBattleInitiate;
    public class OnBattleInitiateArgs : EventArgs
    {
        public Player player;
    }

    public event EventHandler<OnEnemySelectArgs> OnEnemySelect;
    public class OnEnemySelectArgs : EventArgs
    {
        public Enemy enemy;
        public bool isSelected;
    }

    public event EventHandler<OnEnemyAttackedArgs> OnEnemyAttacked;
    public class OnEnemyAttackedArgs : EventArgs
    {
        public Enemy enemy;
    }

    //------ Battle Notebook Events ------
    public event EventHandler<EventArgs> OnBattleNotebookInPosition;

    public event EventHandler<EventArgs> OnBattleFinish;

    public event EventHandler<EventArgs> OnBattleNotebookBackHome;

    //------ Knight Battle Events ------
    public event EventHandler<OnKnightAttackArgs> OnKnightAttack_1UnsheatheSword;

    public event EventHandler<OnKnightAttackArgs> OnKnightAttack_1Hit;

    public class OnKnightAttackArgs : EventArgs
    {
        public BattlePlayerAnimator player;
        public float volume;
    }

    public event EventHandler<EventArgs> OnPlayerStandardHit;

    //------ Enemy Battle Events ------
    public event EventHandler<OnEnemyDamagedArgs> OnEnemyDamaged;

    public class OnEnemyDamagedArgs : EventArgs
    {
        public BattleEnemyAnimator enemy;
    }

    //------ Functions for other scripts to cause events ------
    public void InitiateBattle(OnBattleInitiateArgs args)
    {
        OnBattleInitiate?.Invoke(this, args);
    }

    public void PlayerSelected(OnPlayerSelectArgs args)
    {
        OnPlayerSelect?.Invoke(this, args);
    }

    public void EnemySelected(OnEnemySelectArgs args)
    {
        OnEnemySelect?.Invoke(this, args);
    }

    public void EnemyAttacked(OnEnemyAttackedArgs args)
    {
        OnEnemyAttacked?.Invoke(this, args);
    }

    public void MouseClicked(OnMouseClickedEventArgs args)
    {
        OnMouseClicked?.Invoke(this, args);
    }

    public void BattleNotebookInPosition()
    {
        OnBattleNotebookInPosition?.Invoke(this, EventArgs.Empty);
    }

    public void BattleFinish()
    {
        OnBattleFinish?.Invoke(this, EventArgs.Empty);
    }

    public void BattleNotebookBackHome()
    {
        OnBattleNotebookBackHome?.Invoke(this, EventArgs.Empty);
    }

    public void KnightAttack_1UnsheatheSword(OnKnightAttackArgs args)
    {
        OnKnightAttack_1UnsheatheSword?.Invoke(this, args);
    }

    public void KnightAttack_1Hit(OnKnightAttackArgs args)
    {
        OnKnightAttack_1Hit?.Invoke(this, args);
    }

    public void PlayerStandardHit()
    {
        OnPlayerStandardHit?.Invoke(this, EventArgs.Empty);
    }

    public void EnemyDamaged(OnEnemyDamagedArgs args)
    {
        OnEnemyDamaged?.Invoke(this, args);
    }

}
