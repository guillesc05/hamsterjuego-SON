using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class BonkAudioComponent : MonoBehaviour
{
    [SerializeField] private EventReference _bonkEvent;
    [SerializeField] private string _surfaceParameter = "Surface";
    [SerializeField] private string _forceParameter = "Force";

    [SerializeField] private float _minForce = 0f;
    [SerializeField] private float _maxForce = 50f;


    void Start()
    {
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        SurfaceType surface = GroundDetector.SurfaceFromString(other.gameObject.tag);
        Debug.Log(surface.ToString());

        float force = other.relativeVelocity.magnitude;
        force = Mathf.Clamp(force, _minForce, _maxForce);
        force = (force - _minForce) / (_maxForce - _minForce);

        PlayBonkSound(surface, force);
    }

    private void PlayBonkSound(SurfaceType surface, float force)
    {
        EventInstance freeInstance = RuntimeManager.CreateInstance(_bonkEvent);
        freeInstance.setParameterByName(_forceParameter, force);
        freeInstance.setParameterByNameWithLabel(_surfaceParameter, surface.ToString());
        freeInstance.start();
        freeInstance.release();
    }

    void OnDestroy()
    {
    }
}
