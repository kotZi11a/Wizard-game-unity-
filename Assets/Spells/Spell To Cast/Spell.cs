using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Spell : MonoBehaviour
{
    public bool _isProjectile;
    public SpellScriptbleObject spellToCast;

    private Rigidbody _rigidBody;
    private Vector3 _startForward;

    
    private void Awake()
    {
        _rigidBody = this.GetComponent<Rigidbody>();
        _startForward = this.transform.forward;
        Destroy(this.gameObject, spellToCast.lifeTime);
    }
    private void FixedUpdate()
    {
        if (spellToCast.speed > 0) _rigidBody.AddForce(_startForward * spellToCast.speed);
    }

}
