using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class RollingAudioComponent : MonoBehaviour
{
    [SerializeField]  private EventReference _movementEvent;
    [SerializeField] private string _surfaceParameter = "Surface";
    [SerializeField] private string _speedParameter = "Speed";

    [SerializeField] private float maxSpeed = 7;
    [SerializeField] private float minSpeed = 1;
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private MovementComponent _movementComponent;

    private EventInstance _eventInstance;

    void Start()
    {
        // Initialize the movement event as an instance
        _eventInstance = RuntimeManager.CreateInstance(_movementEvent);
        RuntimeManager.AttachInstanceToGameObject(_eventInstance, gameObject);
        _eventInstance.start();
    }

    void Update()
    {
        bool grounded = _groundDetector.IsGrounded();

        if (grounded)
        {
            SurfaceType surface = _groundDetector.GetGroundSurface();
            
            float speed = _movementComponent.getSpeed();

            speed = (speed - minSpeed)/(maxSpeed-minSpeed);
            Debug.Log(speed);

            _eventInstance.setParameterByName(_speedParameter, speed);
            _eventInstance.setParameterByNameWithLabel(_surfaceParameter, surface.ToString());
        }

        else _eventInstance.setParameterByName(_speedParameter, 0);
    }

    void OnDestroy()
    {
        _eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        _eventInstance.release();
    }
}
