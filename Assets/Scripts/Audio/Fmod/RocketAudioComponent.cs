using System;
using Unity.VisualScripting;
using UnityEngine;

public class RocketAudioComponent : MonoBehaviour
{

    [SerializeField] private FMODUnity.EventReference engineEvent;
    private FMOD.Studio.EventInstance engineEventInstance;

    [SerializeField] private Impulsor engine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        engineEventInstance = FMODUnity.RuntimeManager.CreateInstance(engineEvent);
        engineEventInstance.start();
    }

    // Update is called once per frame
    void Update()
    {
        if(engine.EngineEnabled() || engine.GetEngineProgress() >= 1) {
            engineEventInstance.setParameterByName("EngineProgress", Math.Clamp(engine.GetEngineProgress(), 0.1f, 1.1f));
        }
        else
        {
            engineEventInstance.setParameterByName("EngineProgress", 0);
        }
    }

    private void OnDestroy()
    {
        // Liberar siempre la instancia al destruir el objeto para evitar fugas de memoria
        engineEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        engineEventInstance.release();
    }
}
