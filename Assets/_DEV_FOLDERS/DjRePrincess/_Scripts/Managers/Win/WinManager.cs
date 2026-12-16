using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

// Purpose: If Game State is Win, then roll the WinSequence()
public class WinManager : MonoBehaviour
{

    // TODO: no win sound yet 

    //[SerializeField] private AudioSource winSoundSource;

    private void Start()
    {
        //winSoundSource = GetComponent<AudioSource>();
    }

    private void GameManagerOnOnGameStateChanged(GameState state)
    {
        if (state == GameState.Win)
        {
            StartCoroutine(WinSequence());
        }
    }

    private IEnumerator WinSequence()
    {
        //PlayWinSound();
        print("Player Wins");
        yield return new WaitForSeconds(1);
    }

    //private void PlayWinSound()
    //{
    //    if (winSoundSource.isPlaying)
    //    {
    //        return;
    //    }
    //    winSoundSource.Play();

    //    // do i need to stop it ?
    //}


    // ------------------- default 

    private void Awake()
    {
        // subcribe to game state changed event 
        GameManager.OnGameStateChanged += GameManagerOnOnGameStateChanged;
    }

    private void OnDestroy()
    {
        // unsubcribe to event when this class gets destroyed 
        GameManager.OnGameStateChanged -= GameManagerOnOnGameStateChanged;
    }
}