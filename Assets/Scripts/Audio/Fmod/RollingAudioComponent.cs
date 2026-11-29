using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class RollingAudioComponent : MonoBehaviour
{
    [SerializeField]  private EventReference _movementEvent;
    [SerializeField] private string _surfaceParameter = "Surface";
    [SerializeField] private string _rollingParameter = "Rolling";
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private MovementComponent _movementComponent;

    private EventInstance _eventInstance;
    private SurfaceType _currentSurface = SurfaceType.Invalid;
    private bool _isPlaying = false;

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
            if (surface != _currentSurface)
            {
                _currentSurface = surface;
                Debug.Log($"Surface set to: {surface.ToString()}");
                _eventInstance.setParameterByNameWithLabel(_surfaceParameter, surface.ToString());
            }

            _eventInstance.setParameterByNameWithLabel(
                _rollingParameter, 
                _movementComponent.IsMoving() ? "True" : "False"
            );
        }

        bool shouldPlay = grounded && _movementComponent.IsMoving();
        if(shouldPlay && !_isPlaying)
        {
            _isPlaying = true;
            _eventInstance.setParameterByNameWithLabel( _rollingParameter, "True");
        }

        else if(!shouldPlay && _isPlaying)
        {
            _isPlaying = false;
            _eventInstance.setParameterByNameWithLabel( _rollingParameter, "False");
        }
    }

    void OnDestroy()
    {
        _eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        _eventInstance.release();
    }
}
