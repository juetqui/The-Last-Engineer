using UnityEngine;

public class DetectPlayerToOpen : MonoBehaviour
{
    public Animator _animatorDoor1 = default;
    public Animator _animatorDoor2 = default;

    private void Awake()
    {
        if (!_animatorDoor1)
        {
            _animatorDoor1 = GetComponentInChildren<Animator>();
            _animatorDoor2 = GetComponentInChildren<Animator>();

        }
    }

    private void OnTriggerEnter(Collider coll)
    {
        if (coll.TryGetComponent(out PlayerController player))
        {
            _animatorDoor1.SetBool("IsPlayerNear", true);
            _animatorDoor2.SetBool("IsPlayerNear", true);

        }
    }

    private void OnTriggerExit(Collider coll)
    {
        if (coll.TryGetComponent(out PlayerController player))
        {
            _animatorDoor1.SetBool("IsPlayerNear", false);
            _animatorDoor2.SetBool("IsPlayerNear", false);

        }
    }
}
