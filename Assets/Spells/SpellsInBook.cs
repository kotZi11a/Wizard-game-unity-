using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellsInBook : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private GameObject player;
    [SerializeField] private Image icon;
    [SerializeField] private Color defaultColor;
    [SerializeField] private int numberSpell;
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        Color tempColor = defaultColor;
        tempColor.a -= 0.2f;
        icon.color = tempColor;
        player.GetComponent<PlayerController>().SelectSpell(numberSpell);
    }
    
    public void UnSelecte() 
    { 
        icon.color = defaultColor; 
    }


}
