using UnityEngine;
using UnityEngine.EventSystems;

public class DirectionalButtonListener : MonoBehaviour, ISelectHandler, IPointerEnterHandler
{
    private static int lastSelectedIndex = -1;

    public void OnSelect(BaseEventData eventData)
    {
        CalculateDir();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        // A dragged slider keeps the selection while the cursor passes over other controls.
        if (eventData.dragging) return;

        CalculateDir();
    }

    private void PlaySoundUp()
    {
        UIButtonsManager.Instance.PlaySoundUp();
    }

    private void PlaySoundDown()
    {
        UIButtonsManager.Instance.PlaySoundDown();
    }
    
    private void CalculateDir()
    {
        // A slider is placed in the panel by its row, not by its own position inside the row.
        Transform placed = TryGetComponent(out OptionsSlider slider) ? slider.Row : transform;
        int index = placed.GetSiblingIndex();

        if (lastSelectedIndex == -1 || lastSelectedIndex == index)
        {
            lastSelectedIndex = index;
            return; 
        }

        if (index > lastSelectedIndex)
            PlaySoundDown();
        else if (index < lastSelectedIndex)
            PlaySoundUp();

        lastSelectedIndex = index;
    }
}
