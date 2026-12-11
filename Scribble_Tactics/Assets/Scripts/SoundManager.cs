using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundManager: MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private float volume = 1f;

    [SerializeField] private AudioClipsRefsSO audioClipRefsSO;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        EventManager.Instance.OnPlayerSelect += EventManager_OnPlayerSelect;
        
        EventManager.Instance.OnEnemySelect += EventManager_OnEnemySelect;

        EventManager.Instance.OnKnightAttack_1UnsheatheSword += EventManager_OnKnightAttack_1UnsheatheSword;
        EventManager.Instance.OnKnightAttack_1Hit += EventManager_OnKnightAttack_1Hit;

        EventManager.Instance.OnPlayerStandardHit += EventManager_OnPlayerStandardHit;

        EventManager.Instance.OnEnemyDamaged += EventManager_OnEnemyDamaged;
    }

    private void EventManager_OnEnemySelect(object sender, EventManager.OnEnemySelectArgs e)
    {
        Enemy enemy = e.enemy;
        
        if (e.isSelected)
            PlaySound(audioClipRefsSO.selectedPlayer, enemy.transform.position, volume = 1f);

        if (!e.isSelected)
            PlaySound(audioClipRefsSO.deselectedPlayer, enemy.transform.position, volume = 1f);
    }

    private void EventManager_OnPlayerSelect(object sender, EventManager.OnPlayerSelectArgs e)
    {
        Player player = e.player;

        if (e.isSelected)
            PlaySound(audioClipRefsSO.selectedPlayer, player.transform.position, volume = 1f);

        if(!e.isSelected)
            PlaySound(audioClipRefsSO.deselectedPlayer, player.transform.position, volume = 1f);
    }

    private void EventManager_OnKnightAttack_1UnsheatheSword(object sender, EventManager.OnKnightAttackArgs e)
    {
        BattlePlayerAnimator player = e.player;
        PlaySound(audioClipRefsSO.knightAttack_1Unsheathe, player.transform.position, volume = e.volume);
    }

    private void EventManager_OnKnightAttack_1Hit(object sender, EventManager.OnKnightAttackArgs e)
    {
        BattlePlayerAnimator player = e.player;
        PlaySound(audioClipRefsSO.knightAttack_1Hit, player.transform.position, volume = e.volume);
    }

    private void EventManager_OnPlayerStandardHit(object sender, EventArgs e)
    {
        //Commented out because some different sounds will go here in the future
    }

    private void EventManager_OnEnemyDamaged(object sender, EventManager.OnEnemyDamagedArgs e)
    {
        PlaySound(audioClipRefsSO.enemyDamaged, e.enemy.transform.position, volume);
    }

    //-----------The sound playing functions themselves----------
    private void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume)
    {
        AudioSource.PlayClipAtPoint(audioClipArray[Random.Range(0, audioClipArray.Length)], position, volume);
    }

    private void PlaySound(AudioClip audioClip, Vector3 position, float volume)
    {
        AudioSource.PlayClipAtPoint(audioClip, position, volume);
    }

    public void PlayFootsteps(Vector3 position, float volume)
    {
        PlaySound(audioClipRefsSO.knightFootstep, position, volume);
    }
    
}
