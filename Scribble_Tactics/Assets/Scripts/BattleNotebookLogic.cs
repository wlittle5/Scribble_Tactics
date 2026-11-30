using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class BattleNotebookLogic : MonoBehaviour
{
    [SerializeField] float slideSpeed = 1f;
    [SerializeField] Transform playerCharacter;
    [SerializeField] Transform enemyCharacter;
    [SerializeField] Transform playerCharacterSpawnPoint;
    [SerializeField] Transform enemyCharacterSpawnPoint;   

    private bool isBattleInitiated;
    Vector3 targetBookPosition;

    void Start()
    {
        EventManager.Instance.OnBattleInitiate += EventManager_OnBattleInitiate;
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

    private void MoveBookIntoPosition()
    {
        transform.position += (targetBookPosition - transform.position) * slideSpeed * Time.deltaTime;

        float reachedDistance = 0.1f;
        if (Vector3.Distance(transform.position, targetBookPosition) < reachedDistance)
        {
            transform.position = targetBookPosition;
            EventManager.Instance.BattleNotebookInPosition();
            SpawnCombatants();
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
