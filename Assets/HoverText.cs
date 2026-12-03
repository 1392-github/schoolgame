using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea(3, 10)] public string text;
    bool activedSelf;
    public void OnPointerEnter(PointerEventData eventData)
    {
        activedSelf = true;
        TopCanvas.instance.hoverText.Open(text);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        activedSelf = false;
        TopCanvas.instance.hoverText.Close();
    }
    void OnDestroy()
    {
        if (activedSelf)
        {
            TopCanvas.instance.hoverText.Close();
        }
    }
}
