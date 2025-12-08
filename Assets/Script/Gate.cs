using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    public AudioSource scoreMusic;
    public GameManager manager;
    bool addedScore;
    // Start is called before the first frame update
    void Start()
    {
        manager = GameManager.FindObjectOfType<GameManager>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.transform.root.CompareTag("Player") || addedScore)
        {
            return;
        }
        addedScore = true;
        scoreMusic.Play();
        manager.UpdateScore(1);
    }
}
