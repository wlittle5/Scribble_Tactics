using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class PlayerCharactersSO : ScriptableObject
{
    //Prefabs
    public Transform prefab;
    public Transform battlePrefab;
    
    //Stats
    public int level;
    public int maxHealth;
    public int maxAbilityPoints;
    public int maxDamage;
    public int luck;
}
