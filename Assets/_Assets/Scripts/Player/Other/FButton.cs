using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private PlayerRoot playerRoot;
    public void OnPointerDown(PointerEventData eventData)
    {
        playerRoot.inputF.OnClick(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        playerRoot.inputF.OnClick(false);
    }
}
