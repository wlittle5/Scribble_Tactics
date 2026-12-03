using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class BattleNotebookLogic : MonoBehaviour
{
    [SerializeField] float slideSpeed = 1f;
    [SerializeField] float rotationSpeed = 1f;
    [SerializeField] Transform battleNotebookAnchor;
    [SerializeField] Transform notebookVisual;
    [SerializeField] Transform playerCharacter;
    [SerializeField] Transform enemyCharacter;
    [SerializeField] Transform playerCharacterSpawnPoint;
    [SerializeField] Transform enemyCharacterSpawnPoint;   

    private bool isBattleInitiated;
    Vector3 targetBookPosition;

    void Start()
    {
        EventManager.Instance.OnBattleInitiate += EventManager_OnBattleInitiate;
        EventManager.Instance.OnBattleFinish += EventManager_OnBattleFinish;
    }

    void Update()
    {
        if (isBattleInitiated)
        {
            MoveBookIntoPosition();
        }
    }

    private void EventManager_OnBattleInitiate(object sender, EventManager.OnBattleInitiateArgs e)
    {
        targetBookPosition = e.player.transform.position;
        targetBookPosition.z = transform.position.z; 
        isBattleInitiated = true;
    }

    private void EventManager_OnBattleFinish(object sender, EventArgs e)
    {
        while (transform.position != battleNotebookAnchor.position) 
        {
            transform.position += (targetBookPosition - transform.position) * slideSpeed * Time.deltaTime;
        }

      /*  float reachedDistance = 1f;
        if (Vector3.Distance(transform.position, battleNotebookAnchor.position) < reachedDistance)
        {
            transform.position = battleNotebookAnchor.position;
            EventManager.Instance.BattleNotebookBackHome();
        }
      */
    }

    private void MoveBookIntoPosition()
    {
        transform.position += (targetBookPosition - transform.position) * slideSpeed * Time.deltaTime;
        notebookVisual.rotation = Quaternion.Euler(0, -180, 0);
        
        float reachedDistance = 1f;
        if (Vector3.Distance(transform.position, targetBookPosition) < reachedDistance)
        {
            transform.position = targetBookPosition;
            SpawnCombatants();
            EventManager.Instance.BattleNotebookInPosition();
            isBattleInitiated = false;
        }

    }
  
    private void SpawnCombatants()
    {
        Transform player = Instantiate(playerCharacter, playerCharacterSpawnPoint);
        Transform enemy = Instantiate(enemyCharacter, enemyCharacterSpawnPoint);

        player.localPosition = Vector3.zero;
        enemy.localPosition = Vector3.zero;
    }
}
