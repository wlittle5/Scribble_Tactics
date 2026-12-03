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

    private Transform player;
    private Transform enemy;

    private bool isBattleInitiated;
    private bool isBattleFinished;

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
            MoveBookIntoBattlePosition();
        }

        if (isBattleFinished)
        {
            MoveBookBackToAnchor();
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
       isBattleFinished = true;
    }

    private void MoveBookIntoBattlePosition()
    {
        transform.position += (targetBookPosition - transform.position) * slideSpeed * Time.deltaTime;
        notebookVisual.rotation = Quaternion.Euler(0, -180, 0);
        
        float reachedDistance = 0.1f;
        if (Vector3.Distance(transform.position, targetBookPosition) < reachedDistance)
        {
            SpawnCombatants();
            EventManager.Instance.BattleNotebookInPosition();
            isBattleInitiated = false;
        }

    }

    private void MoveBookBackToAnchor()
    {
        DeactivateCombatants();

        transform.position += (battleNotebookAnchor.position - transform.position) * slideSpeed * Time.deltaTime;

        float reachedDistance = 0.1f;
        if (Vector3.Distance(transform.position, battleNotebookAnchor.position) < reachedDistance)
        {
            isBattleFinished = false;
            EventManager.Instance.BattleNotebookBackHome();
            DestroyCombatants();
            notebookVisual.rotation = Quaternion.Euler(0, -180, -15);
        }
    }

    private void SpawnCombatants()
    {
        player = Instantiate(playerCharacter, playerCharacterSpawnPoint);
        enemy = Instantiate(enemyCharacter, enemyCharacterSpawnPoint);

        player.localPosition = Vector3.zero;
        enemy.localPosition = Vector3.zero;
    }

    private void DeactivateCombatants()
    {
        player.gameObject.SetActive(false);
        enemy.gameObject.SetActive(false);
    }
    private void DestroyCombatants()
    {
        Destroy(player.gameObject);
        Destroy(enemy.gameObject);
    }
    
}
