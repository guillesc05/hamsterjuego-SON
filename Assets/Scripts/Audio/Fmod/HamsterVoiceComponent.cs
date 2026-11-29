using UnityEngine;
using UnityEngine.Events;
using FMOD.Studio;
using FMODUnity;

public class HamsterVoiceComponent : MonoBehaviour
{
    [SerializeField]  
    private EventReference _movementEvent;

    [SerializeField]
    [Range(0.0f, 1.0f)]
    private float _soundChance = 0.1f;

    [SerializeField]
    private MovementComponent movementComponent;
    
    private EventInstance _eventInstance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Subscribe to the event of the hamster starting its movement
        movementComponent.StartedMoving.AddListener(OnHamsterBeganMoving);

        // Initialize the movement event as an instance
        _eventInstance = RuntimeManager.CreateInstance(_movementEvent);
        RuntimeManager.AttachInstanceToGameObject(_eventInstance, gameObject);
    }

    void OnHamsterBeganMoving()
    {
        float roll = Random.Range(0.0f, 1.0f);
        if(roll <= _soundChance)
            _eventInstance.start();
    }


    void OnDestroy()
    {
        _eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        _eventInstance.release();
    }
}
