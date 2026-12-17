using System;
using UnityEngine;
using System.Collections;

public class DeathEffects : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private ParticleSystem E1;
    [SerializeField] private ParticleSystem E2;

    public AudioClip enemyDeathSound;
    void Start()
    {
        E1.Play();
        E2.Play();
        StartCoroutine(DeathSoundRoutine());
    }

    private IEnumerator DeathSoundRoutine()
    {
        yield return new WaitForSeconds(0.1f);
        SoundManager.sfx.PlayAtPoint(enemyDeathSound, transform.position);
        Destroy(this.gameObject);
    }
}
    