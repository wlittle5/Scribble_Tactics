using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundFoleyManager : MonoBehaviour
{
    [SerializeField] AudioSource kidsTalking;
    [SerializeField] AudioSource adultsTalking;

    void Start()
    {
        EventManager.Instance.OnBattleInitiate += EventManager_OnBattleInitiate;
        EventManager.Instance.OnBattleFinish += EventManager_OnBattleFinish;
    }

    private void EventManager_OnBattleInitiate(object sender, EventManager.OnBattleInitiateArgs args)
    {
        kidsTalking.mute = true;
        adultsTalking.mute = true;
    }

    private void EventManager_OnBattleFinish(object sender, EventArgs e)
    {
        kidsTalking.enabled = false;
        adultsTalking.enabled = false;
    }
}
