using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static Unity.Cinemachine.CinemachineSplineDolly;

public class PlayerController : MonoBehaviour
{
    
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private CinemachineCamera _camera;

    [Header("Spell setting")]
    [SerializeField] private Transform pointToCast;
    [SerializeField] private Canvas spellBook;
    [SerializeField] private SpellsInBook[] spellsInBook;
    [SerializeField] private bool[] selectedSpells = new bool[2];
    [SerializeField] private Spell[] spells;

    [SerializeField] private float speed;

    private Vector2 _move;
    private bool _isCasting = false;


    private void Start()
    {
        spellBook.enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _isCasting = false;
    }

    private void Update()
    {
        _characterController.Move((GetForward() * _move.y + GetRight() * _move.x) * speed * Time.deltaTime);

    }
    void OnCast()
    {
        if (_isCasting)
        {
            int numSpellToCast = 0;
            for (int i = 0; i < selectedSpells.Length; i++)
                numSpellToCast += selectedSpells[i] ? i + 1 : 0;
            if (numSpellToCast > 0)
            {
                CastSpell(numSpellToCast - 1);
            }
            Debug.Log(numSpellToCast);
        }
        ExitSelectMenu();
    }
    void CastSpell(int spellId)
    {
        if (spells[spellId]._isProjectile)
            Instantiate(spells[spellId], pointToCast.position, pointToCast.rotation.normalized);
        else
            Instantiate(spells[spellId], pointToCast.position, pointToCast.rotation, pointToCast);
    }
    void OnSelectSpell(InputValue value)
    {
        float cast = value.Get<float>();
        Debug.Log(cast);
        if (cast > 0.5f)
        {
            EnterSelectMenu();
        }
        else
        {
            ExitSelectMenu();
        }
        
    }
    public void SelectSpell(int i)
    {
        selectedSpells[i] = true;
        Debug.Log(selectedSpells[i]);
    }
    void EnterSelectMenu()
    {
        _camera.GetComponent<CinemachineInputAxisController>().enabled = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        spellBook.enabled = true;
        _isCasting = true;
    }
    public void ExitSelectMenu()
    {
        if (_isCasting)
        {
            System.Array.Fill(selectedSpells, false);
            for (int i = 0; i < spellsInBook.Length; i++)
            {
                spellsInBook[i].UnSelecte();
            }
            _isCasting = false;
            spellBook.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _camera.GetComponent<CinemachineInputAxisController>().enabled = true;
        }
    }
    void OnMove(InputValue value)
    {
        _move = value.Get<Vector2>();
    }
    private Vector3 GetForward()
    {
        Vector3 forward = _camera.transform.forward;
        forward.y = 0;
        return forward.normalized;
    }
    private Vector3 GetRight()
    {
        Vector3 Right = _camera.transform.right;
        Right.y = 0;
        return Right.normalized;
    }
}
