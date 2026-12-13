using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject pauseScreen;
    public GameObject gameOverScreen;


    public int score;
    public bool isGameOver;


    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        pauseScreen.SetActive(false);
        gameOverScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        UpdateScore();
        if(Input.GetKeyDown(KeyCode.Escape) && isGameOver == false)
        {
            Pause();
        }
        if(isGameOver)
        {
            gameOverScreen.SetActive(true);
        }
    }

    private void UpdateScore()
    {
        scoreText.text = "Score : " + score;
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
    
    private void Pause()
    {
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }
    public void TryAgain()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;
    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }
}