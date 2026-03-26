using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI recordText;

    private float surviveTime;
    private bool isGameOver;

    public float playerMoveSpdRatio { get; private set; } = 1f;
    public float moveSpdMaxTime = 5f;
    public float moveSpdTimer = 0f;
    public float boardSpdRatio { get; private set; } = 1f;
    public float boardSpdMaxTime = 5f;
    public float boardSpdTimer = 0f;

    public event Action clearBullet;

    public void CallClearBulletEvent()
    {
        clearBullet?.Invoke();
    }

    void Start()
    {
        surviveTime = 0f;
        isGameOver = false;

        gameOverText.SetActive(false);
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
            return;
        }

        surviveTime += Time.deltaTime;
        timeText.text = $"Time: {surviveTime:f1}";

        if (playerMoveSpdRatio != 1f)
        {
            moveSpdTimer += Time.deltaTime;
            if (moveSpdTimer >= moveSpdMaxTime)
            {
                moveSpdTimer = 0;
                playerMoveSpdRatio = 1f;
            }
        }

        if (boardSpdRatio != 1f)
        {
            boardSpdTimer += Time.deltaTime;
            if (boardSpdTimer >= boardSpdMaxTime)
            {
                boardSpdTimer = 0;
                boardSpdRatio = 1f;
            }
        }
    }

    public void EndGame()
    {
        isGameOver = true;
        gameOverText.SetActive(true);

        float bestRecord = PlayerPrefs.GetFloat("BestTime");

        bestRecord = Mathf.Max(surviveTime, bestRecord);
        PlayerPrefs.SetFloat("BestTime", bestRecord);

        recordText.text = $"Best Record: {bestRecord:f1}";
    }

    public void ChangePlayerSpeed(float scale)
    {
        playerMoveSpdRatio = scale;
    }

    public void ChangeBoaredSpeed(float scale)
    {
        boardSpdRatio = scale;
    }
}
