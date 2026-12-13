using System;
using UnityEngine.Audio;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public SoundScript[] sounds;

    void Awake(){
        foreach(SoundScript sound in sounds){
            sound.source = gameObject.AddComponent<AudioSource>();
            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume;
            sound.source.pitch = sound.pitch;
        }
    }
    public void Play(string name){
        SoundScript s = Array.Find(sounds, sound => sound.name == name);
        s.source.Play();
    }
}
