using UnityEngine;
using UnityEngine.EventSystems; 
public class UIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public GameObject Skill;

   
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Button Pressed!"); 
        if (Skill != null)
        {
            Skill.SetActive(true);
        }
    }

    
    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Button Released!"); 
        if (Skill != null)
        {
            Skill.SetActive(false);
        }
    }

   
}