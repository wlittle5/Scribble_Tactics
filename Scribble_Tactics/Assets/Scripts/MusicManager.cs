using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioSource regularBackgroundMusic;
    [SerializeField] AudioSource battleMusic;

    void Start()
    {
        EventManager.Instance.OnBattleInitiate += EventManager_OnBattleInitiate;
        EventManager.Instance.OnBattleFinish += EventManager_OnBattleFinish;
    }

    private void EventManager_OnBattleInitiate(object sender, EventManager.OnBattleInitiateArgs args)
    {
        regularBackgroundMusic.mute = true;
        battleMusic.enabled = true;
    }

    private void EventManager_OnBattleFinish(object sender, EventArgs e)
    {
        battleMusic.enabled = false;
        regularBackgroundMusic.mute = false;
    }
}
