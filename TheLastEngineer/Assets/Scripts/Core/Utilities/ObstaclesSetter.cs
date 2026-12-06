using UnityEngine;

public class ObstaclesSetter : MonoBehaviour
{
    [SerializeField] private PlayerObstacleTrigger _trigger;
    [SerializeField] private GameObject[] _obstacles;

    private Collider _collider;
    
    private void OnEnable()
    {
        _trigger.OnPlayerEntered += SetObstacles;
    }

    private void OnDisable()
    {
        _trigger.OnPlayerEntered -= SetObstacles;
    }
    
    void Awake()
    {
        _collider = GetComponent<Collider>();
        SetObstacles(false);
    }

    private void SetObstacles(bool playerEntered)
    {
        _collider.isTrigger = !playerEntered;

        foreach (var obstacle in _obstacles)
        {
            obstacle.SetActive(playerEntered);
        }
    }
}
