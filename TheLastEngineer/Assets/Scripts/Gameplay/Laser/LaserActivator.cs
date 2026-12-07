using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LaserActivator : MonoBehaviour, ILaserReceptor
{
    private List<LaserController> _lasers = default;
    public int _laserRecived;
    public bool LaserStartsInitialized { get; private set; }

    private void Awake()
    {
        _lasers = GetComponentsInChildren<LaserController>().ToList();
        LaserStartsInitialized = _lasers.First().StartsInitialized;
    }

    // The incoming beam's state does not matter: each child laser reports its own state downstream.
    public void LaserReceived(GlitchState emitterState)
    {
        _laserRecived++;
        if (_laserRecived < 2)
        {
            foreach (var laser in _lasers)
            {
                laser.LaserReceived();
            }
        }
         
    }

    public void LaserNotReceived(GlitchState emitterState)
    {
        _laserRecived--;
        if (_laserRecived <= 0)
        {
            foreach (var laser in _lasers)
            {
                laser.LaserNotReceived();
            }
        }

    }
}
