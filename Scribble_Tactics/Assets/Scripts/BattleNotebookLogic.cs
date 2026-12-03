using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleNotebookLogic : MonoBehaviour
{
    [SerializeField] float slideSpeed = 1f;
    [SerializeField] Transform playerCharacterSpawnPoint;
    [SerializeField] Transform enemyCharacterSpawnPoint;

    private Player player;
    private Enemy enemy;

    private Transform battlePlayerCharacter;
    private Transform battleEnemyCharacter;

    private PlayerCharactersSO playerCharacterSO;
    private EnemyCharactersSO enemyCharacterSO;

    private bool isBattleInitiated;
    private bool isBattleFinished;

    Vector3 targetBookPosition;
    Vector3 anchorCoordinates;

    private void Awake()
    {
        anchorCoordinates = transform.position;
    }

    void Start()
    {
        EventManager.Instance.OnBattleInitiate += EventManager_OnBattleInitiate;
        EventManager.Instance.OnEnemyAttacked += EventManager_OnEnemyAttacked;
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
        player = e.player;

        targetBookPosition = e.player.transform.position;
        targetBookPosition.z = transform.position.z;

        playerCharacterSO = e.player.playerSO;
        isBattleInitiated = true;
    }

    private void EventManager_OnBattleFinish(object sender, EventArgs e)
    {
       isBattleFinished = true;
    }

    private void EventManager_OnEnemyAttacked(object sender, EventManager.OnEnemyAttackedArgs e)
    {
        enemy = e.enemy;

        enemyCharacterSO = e.enemy.enemySO;
    }

    private void MoveBookIntoBattlePosition()
    {
        transform.position += (targetBookPosition - transform.position) * slideSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, -180, 0);

        float distanceReached = 0.1f;
        if (Vector3.Distance(transform.position, targetBookPosition) < distanceReached) 
        {
            SpawnCombatants();
            EventManager.Instance.BattleNotebookInPosition();
            isBattleInitiated = false;
        }

    }

    private void MoveBookBackToAnchor()
    {
        DeactivateCombatants();

        transform.position += (anchorCoordinates - transform.position) * slideSpeed * Time.deltaTime;

        float distanceReached = 0.1f;
        if (Vector3.Distance(transform.position, anchorCoordinates) < distanceReached)
        {
            isBattleFinished = false;
            EventManager.Instance.BattleNotebookBackHome();
            DestroyCombatants();
            transform.rotation = Quaternion.Euler(0, -180, -15);
        }
    }

    private void SpawnCombatants()
    {
        battlePlayerCharacter = Instantiate(playerCharacterSO.battlePrefab, playerCharacterSpawnPoint);
        battleEnemyCharacter = Instantiate(enemyCharacterSO.battlePrefab, enemyCharacterSpawnPoint);

        battlePlayerCharacter.localPosition = Vector3.zero;
        battleEnemyCharacter.localPosition = Vector3.zero;
    }

    private void DeactivateCombatants()
    {
        battlePlayerCharacter.gameObject.SetActive(false);
        battleEnemyCharacter.gameObject.SetActive(false);
    }
    private void DestroyCombatants()
    {
        Destroy(battlePlayerCharacter.gameObject);
        Destroy(battleEnemyCharacter.gameObject);
    }
    
}
