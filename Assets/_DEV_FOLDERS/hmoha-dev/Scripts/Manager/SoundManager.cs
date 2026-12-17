using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager sfx;
    public AudioClip[] sounds;
    public void Start()
    {
        sfx = this;   
    }

    public void Play(int sound, GameObject obj)
    {
        if(obj.GetComponent<AudioSource>() == null)
        {
            obj.AddComponent<AudioSource>();
        }

        AudioSource player = obj.GetComponent<AudioSource>();
        player.spatialBlend = 1;

        try
        {
            player.PlayOneShot(sounds[sound]);
        }
        catch(Exception e)
        {
            Debug.Log("You messed up, stupid idiot lmao: " + e.Message);
        }
    }

    public void PlayAtPoint(int sound, Vector3 position)
    {
        if (sound < 0 || sound >= sounds.Length)
        {
            Debug.LogWarning("Sound index out of range: " + sound);
            return;
        }
        AudioSource.PlayClipAtPoint(sounds[sound], position);
    }   

    public void PlayAtPoint(AudioClip clip, Vector3 position)
    {
        Debug.Log($"PlayAtPoint(clip) called: {(clip ? clip.name : "NULL")}");
       AudioSource.PlayClipAtPoint(clip, position);
    }   
}

