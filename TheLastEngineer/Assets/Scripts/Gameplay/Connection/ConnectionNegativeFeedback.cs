using System.Collections.Generic;
using UnityEngine;

public class ConnectionNegativeFeedback : MonoBehaviour
{
    [SerializeField] private Connection _connection;

    private List<ParticleSystem> _errorPS = new List<ParticleSystem>();

    // Awake y no Start: el evento del nodo pre-asignado sale de Connection.Start.
    private void Awake()
    {
        if (_connection == null) _connection = GetComponentInParent<Connection>();
        _connection.OnIncorrectConnectionChanged += SetErrorActive;

        _errorPS = new List<ParticleSystem>(GetComponentsInChildren<ParticleSystem>());
    }

    private void OnDestroy()
    {
        if (_connection != null)
            _connection.OnIncorrectConnectionChanged -= SetErrorActive;
    }

    // Las particulas loopean (override en el prefab) mientras el nodo incorrecto siga conectado.
    private void SetErrorActive(bool active)
    {
        foreach (var ps in _errorPS)
        {
            if (active) ps.Play();
            else ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
