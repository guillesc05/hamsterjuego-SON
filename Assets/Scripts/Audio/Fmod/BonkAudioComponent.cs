using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class BonkAudioComponent : MonoBehaviour
{
    [SerializeField] private EventReference _bonkEvent;
    [SerializeField] private uint _numEvents = 5;
    [SerializeField] private string _surfaceParameter = "Surface";
    [SerializeField] private string _forceParameter = "Force";

    [SerializeField] private float _minForce = 0f;
    [SerializeField] private float _maxForce = 50f;
    private EventInstance[] _eventInstances;

    private uint _freeEvent = 0;

    void Start()
    {
        _eventInstances = new EventInstance[_numEvents];
        for(int i = 0; i < _numEvents; ++i)
        {
            EventInstance instance = RuntimeManager.CreateInstance(_bonkEvent);
            _eventInstances[i] = instance;
            RuntimeManager.AttachInstanceToGameObject(instance, gameObject);
        }
    }

    void OnCollisionEnter(Collision other)
    {
        SurfaceType surface = GroundDetector.SurfaceFromString(other.gameObject.tag);
        float force = other.thisLinearVelocity.magnitude;
        force = Mathf.Clamp(force, _minForce, _maxForce);
        force = (force - _minForce) / (_maxForce - _minForce);
        PlayBonkSound(surface, force);
    }

    private void PlayBonkSound(SurfaceType surface, float force)
    {
        EventInstance freeInstance = _eventInstances[_freeEvent];
        freeInstance.setParameterByName(_surfaceParameter, force);
        freeInstance.setParameterByNameWithLabel(_forceParameter, force.ToString());
        freeInstance.start();

        _freeEvent = (_freeEvent++) % _numEvents;
    }

    void OnDestroy()
    {
        foreach(EventInstance instance in _eventInstances)
        {
            instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            instance.release();
        }
    }
}
