using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class AudioClipsRefsSO : ScriptableObject
{
    //--- Universal Player sound effects ---
    public AudioClip selectedPlayer;
    public AudioClip deselectedPlayer;
    
    //--- Knight Sound Effects ---
    public AudioClip[] knightFootstep;
    
    //--- Battle Sound Effects ---
    public AudioClip[] knightAttack_1Unsheathe;
    public AudioClip[] knightAttack_1Hit;
    
    public AudioClip[] enemyDamaged;
}
