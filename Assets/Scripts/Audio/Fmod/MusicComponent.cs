using System;
using UnityEngine;

public class MusicComponent : MonoBehaviour
{
    [SerializeField] 
    private float JazzMusicHeight = 100;
    [SerializeField] 
    private float OutsideMusicHeight = 100;
    [SerializeField] 
    private float SpaceMusicHeight = 100;

    [SerializeField] private FMODUnity.EventReference musicEvent;
    private FMOD.Studio.EventInstance musicEventInstance;

    String currentMusic = "Jazz";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicEventInstance = FMODUnity.RuntimeManager.CreateInstance(musicEvent);
        musicEventInstance.start();
    }

    // Update is called once per frame
    void Update()
    {
        String music = "";
        if (transform.position.y < JazzMusicHeight)
        {
            music = "Jazz";
        }
        else if (transform.position.y < OutsideMusicHeight)
        {
            music = "Outside";
        }
        else if (transform.position.y < SpaceMusicHeight)
        {
            music = "Space";
        }

        if (music != currentMusic)
        {
            currentMusic = music;

            musicEventInstance.setParameterByNameWithLabel("Level", currentMusic);
        }
    }
}
