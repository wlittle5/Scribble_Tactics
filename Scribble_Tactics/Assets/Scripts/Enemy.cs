using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Input = UnityEngine.Input;
using UnityEngine.Windows;
using System;
using UnityEngine.Events;
using static ClickLogic;

public class Enemy : MonoBehaviour
{ 
    [SerializeField] GameObject range;
    
    public EnemyCharactersSO enemySO;

    private bool isSelected = false;
    private bool isMoving = false;
    private bool isPlayerSelected; 

    private void Start()
    {
        EventManager.Instance.OnMouseClicked += EventManager_OnMouseClicked;
        EventManager.Instance.OnPlayerSelect += EventManager_OnPlayerSelect;
    }

    private void OnDisable()
    {
        EventManager.Instance.OnMouseClicked -= EventManager_OnMouseClicked;
        EventManager.Instance.OnPlayerSelect -= EventManager_OnPlayerSelect;
    }

    private void EventManager_OnMouseClicked(object sender, EventManager.OnMouseClickedEventArgs e)
    {
        if (e.isEnemy == true && e.objectClicked.collider.gameObject == this.gameObject && !isSelected && !isPlayerSelected || (isPlayerSelected && !e.isWithinRange))
        {
            ShowRange();
        }

        if (e.isEnemy == true && e.objectClicked.collider.gameObject == this.gameObject && !isSelected && isPlayerSelected && e.isWithinRange)
        {
            EventManager.Instance.EnemyAttacked(new EventManager.OnEnemyAttackedArgs { enemy = this });
        }

        if (e.isEnemy != true && isSelected == true)
        {
            HideRange();
        }

        else
        {

        }
    }

    private void EventManager_OnPlayerSelect(object sender, EventManager.OnPlayerSelectArgs e)
    {
        isPlayerSelected = e.isSelected;
    }

    private void ShowRange()
    {
        range.gameObject.SetActive(true);
        isSelected = true;

        EventManager.Instance.EnemySelected(new EventManager.OnEnemySelectArgs
        {
            enemy = this,
            isSelected = isSelected
        });
    }

    private void HideRange()
    {
        range.gameObject.SetActive(false);
        isSelected = false;

        EventManager.Instance.EnemySelected(new EventManager.OnEnemySelectArgs
        {
            enemy = this,
            isSelected = isSelected
        });
    }
    
    public bool IsSelected()
    {
        return isSelected;
    }

    public bool IsMoving() 
    {
        return isMoving;
    }
   
}
