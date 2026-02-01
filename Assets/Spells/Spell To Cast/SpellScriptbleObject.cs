using UnityEngine;

[CreateAssetMenu(fileName = "New spell", menuName = "Spells")]
public class SpellScriptbleObject : ScriptableObject
{
    public float damageAmount = 10f;
    public float manaCost = 1f;
    public float speed = 7f;
    public float lifeTime = 2f;
}
