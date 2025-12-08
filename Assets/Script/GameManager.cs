using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text scoreLabel;
    public Text timeLabel;
    private float time;
    private int score;
    private bool gameOver = false;
    public Animator GameOverAnimator;
    public AudioSource gameOverMusic;

    public Car car;

    public Text gameOverScoreLabel;
    public Text gameOverBestLabel;

    // Start is called before the first frame update
    void Start() 
    {
        UpdateScore(0);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTimer();
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
            (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()))
            {
                if (!(Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began &&
                    EventSystem.current.IsPointerOverGameObject((Input.GetTouch(0).fingerId))))
                {
                    StartGame();
                }
            }
        }
    }

    void UpdateTimer()
    {
        time += Time.deltaTime;
        int timer = (int)time;
        int seconds = timer % 60;
        int minutes = timer / 60;

        string secondRounded = ((seconds < 10) ? "0" : "") + seconds;
        string minuteRounded = ((minutes < 10) ? "0" : "")+ minutes;

        timeLabel.text = minuteRounded + ":" + secondRounded;
    }
    public void UpdateScore(int points)
    {
        score += points;
        scoreLabel.text = score.ToString();
    }

    public void GameOver()
    {
        if (gameOver)
        {
            return;
        }

        SetScore();

        GameOverAnimator.SetTrigger("Game over");
        gameOverMusic.Play();

        car.FallApart();
        gameOver = true;

        foreach (BasicMovement basicMovement in GameObject.FindObjectsOfType<BasicMovement>())
        {
            basicMovement.moveSpeed = 0;
            basicMovement.rotateSpeed = 0;
        }
    }

    void SetScore()
    {
        if (score > PlayerPrefs.GetInt("best"))
        {
            PlayerPrefs.SetInt("best", score);
        }
        gameOverScoreLabel.text = "Score:" + score;
        gameOverBestLabel.text = "Best:" + PlayerPrefs.GetInt("best");
    }

    public void StartGame()
    {
        //UIAnimator.SetTrigger("Start");
        StartCoroutine(LoadScene("Game"));
    }
    IEnumerator LoadScene(string scene)
    {
        yield return new WaitForSeconds(0.6f);

        SceneManager.LoadScene(scene);
    }
}
