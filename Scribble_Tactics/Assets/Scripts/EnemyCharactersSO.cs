using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class EnemyCharactersSO : ScriptableObject
{
    public Transform prefab;
    public Transform battlePrefab;

    public int level;
    public int maxHealth;
    public int maxAbilityPoints;
    public int maxDamage;
    public int luck;
}
