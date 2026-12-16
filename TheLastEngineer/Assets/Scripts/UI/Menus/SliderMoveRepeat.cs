using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Repeats a held left/right on this slider at a fixed pace. The repeat timing belongs to the scene's input
/// module, shared by all menu navigation, so it is only replaced while the slider moves sideways.
/// </summary>
public class SliderMoveRepeat : MonoBehaviour, IMoveHandler, IDeselectHandler
{
    private const float RepeatSeconds = 0.15f;

    // Set only while its timing is replaced.
    private InputSystemUIInputModule _module;
    private float _originalDelay;
    private float _originalRate;

    private void OnDisable() => Restore();

    public void OnMove(AxisEventData eventData)
    {
        if (eventData.moveDir is MoveDirection.Left or MoveDirection.Right)
            Replace(eventData.currentInputModule as InputSystemUIInputModule);
        else
            Restore();
    }

    public void OnDeselect(BaseEventData eventData) => Restore();

    private void Replace(InputSystemUIInputModule module)
    {
        // The legacy input module has no such timing; the slider still moves in steps there.
        if (module == null || module == _module) return;

        Restore();

        _module = module;
        _originalDelay = module.moveRepeatDelay;
        _originalRate = module.moveRepeatRate;
        module.moveRepeatDelay = RepeatSeconds;
        module.moveRepeatRate = RepeatSeconds;
    }

    private void Restore()
    {
        if (_module != null)
        {
            _module.moveRepeatDelay = _originalDelay;
            _module.moveRepeatRate = _originalRate;
        }

        _module = null;
    }
}
