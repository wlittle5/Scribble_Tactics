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

    private float time = 0;

    private bool isBattleInitiated;
    private bool isBattleFinished;

    private Vector3 targetBookPosition;
    private Vector3 anchorCoordinates;
    private Vector3 anchorRotation;
    private Vector3 currentRotation;

    private void Awake()
    {
        anchorCoordinates = transform.position;
        anchorRotation = transform.rotation.eulerAngles;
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

        Vector3 battleRotation = new Vector3(0, 0, 15);
        transform.position += (targetBookPosition - transform.position) * slideSpeed * Time.deltaTime;
        RotateBookIntoPosition(transform.rotation.eulerAngles, battleRotation);

        float distanceReached = 0.1f;
        if ((Vector3.Distance(transform.position, targetBookPosition) < distanceReached) && (Vector3.Distance(currentRotation, battleRotation) < distanceReached)) 
        {
            time = 0f;
            SpawnCombatants();
            EventManager.Instance.BattleNotebookInPosition();
            isBattleInitiated = false;
        }

    }

    private void MoveBookBackToAnchor()
    {
        DeactivateCombatants();

        transform.position += (anchorCoordinates - transform.position) * slideSpeed * Time.deltaTime;
        RotateBookIntoPosition(transform.rotation.eulerAngles, anchorRotation);

        float distanceReached = 0.1f;
        if ((Vector3.Distance(transform.position, anchorCoordinates) < distanceReached) && (Vector3.Distance(currentRotation, anchorRotation) < distanceReached))
        {
            time = 0f;
            Debug.Log(time);
            isBattleFinished = false;
            EventManager.Instance.BattleNotebookBackHome();
            DestroyCombatants();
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

    private void RotateBookIntoPosition(Vector3 startRotation, Vector3 endRotation)
    {
        float rotateSpeed = 0.5f;

        currentRotation = transform.rotation.eulerAngles;

        if (currentRotation != endRotation)
        { 
            time += Time.deltaTime;
            transform.eulerAngles = Vector3.Slerp(startRotation, endRotation, time * rotateSpeed);
            Debug.Log(time);
        }
    } 
}
