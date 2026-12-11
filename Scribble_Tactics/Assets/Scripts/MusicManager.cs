using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioSource regularBackgroundMusic;
    [SerializeField] AudioSource battleMusic;

    [SerializeField] float regMusicFadeIn = 1f;
    [SerializeField] float battleMusicFadeIn = 1f;

    [SerializeField] float regMusicFadeOut = 1f;
    [SerializeField] float battleMusicFadeOut = 1f;

    [SerializeField] float battleMusicVolume = 1f;
    [SerializeField] float regMusicVolume = 1f;
    

    void Start()
    {
        EventManager.Instance.OnBattleInitiate += EventManager_OnBattleInitiate;
        EventManager.Instance.OnBattleFinish += EventManager_OnBattleFinish;
    }

  
    private void EventManager_OnBattleInitiate(object sender, EventManager.OnBattleInitiateArgs args)
    {
        battleMusic.Play();
        StartCoroutine(FadeAudio(regularBackgroundMusic, regMusicFadeOut, 0f));
        StartCoroutine(FadeAudio(battleMusic, battleMusicFadeIn, battleMusicVolume));
    }

    private void EventManager_OnBattleFinish(object sender, EventArgs e)
    {
        StartCoroutine(FadeAudio(battleMusic, battleMusicFadeOut, 0f));
        StartCoroutine(FadeAudio(regularBackgroundMusic, regMusicFadeIn, regMusicVolume));
    }

    private IEnumerator FadeAudio(AudioSource audioSource, float fadeDuration, float targetVolume)
    {
        float startVolume = audioSource.volume;
        float elapsedTime = 0;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / fadeDuration);
            yield return null;
        }

        audioSource.volume = targetVolume;
    }
}
