using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] GameObject GameStartPanel;
    [SerializeField] Button StartGameBtn;
    [SerializeField] GameObject GameOverPanel;
    [SerializeField] Button RetryBtn;
    [SerializeField] TMP_Text GameOverScore;
    [SerializeField] GameObject GameWonPanel;
    [SerializeField] Button ReplayBtn;
    [SerializeField] TMP_Text GameWonScore;
    [SerializeField] TMP_Text GameUIScore;
    [SerializeField] Game game;
    [SerializeField] Player player;
    [SerializeField] List<Image> liveSprites;
    
    void OnEnable()
    {
        game.OnScoreUpdated += UpdateScore;
        player.OnLivesUpdated += UpdateLives;
        StartGameBtn.onClick.AddListener(HandleGameStart);
        RetryBtn.onClick.AddListener(Retry);
        ReplayBtn.onClick.AddListener(Replay);
        GameEvents.OnGameOver += HandleGameOver;
        GameEvents.OnGameWon += HandleGameWon;
        GameEvents.OnRestart += HandlRestart;
    }
    void OnDisable()
    {
        game.OnScoreUpdated -= UpdateScore;
        player.OnLivesUpdated -= UpdateLives;
        StartGameBtn.onClick.RemoveListener(HandleGameStart);
        RetryBtn.onClick.RemoveListener(Retry);
        ReplayBtn.onClick.RemoveListener(Replay);
        GameEvents.OnGameOver -= HandleGameOver;
        GameEvents.OnGameWon -= HandleGameWon;
        GameEvents.OnRestart -= HandlRestart;
    }
    void Start()
    {
       GameStartPanel.SetActive(true);
    }
    void HandleGameOver(){
        GameOverPanel.SetActive(true);
    }
    void HandleGameWon(){
        GameWonPanel.SetActive(true);
    }
    void HandleGameStart()
    {
        GameEvents.GameStart();
        GameStartPanel.SetActive(false);
    }
    void Retry()
    {
        GameEvents.GameRestart();
        GameOverPanel.SetActive(false);
    }
    void Replay()
    {
        GameEvents.GameRestart();
        GameWonPanel.SetActive(false);
    }
    void HandlRestart()
    {
        foreach (Image lifeSprite in liveSprites)
        {
            lifeSprite.enabled = true;
        }
        GameUIScore.text = "Score : " + 0;
        GameOverScore.text = "Your Score : " + 0;
        GameWonScore.text = "Your Score : " + 0;
    }
    void UpdateScore(int score)
    {
        GameUIScore.text = "Score : " + score.ToString();
        GameOverScore.text = "Your Score : " + score.ToString();
        GameWonScore.text = "Your Score : " + score.ToString();
    }
    void UpdateLives(int lives)
    {
        for(int i = liveSprites.Count - 1; i >= 0; i--)
        {
            if(i > lives - 1) liveSprites[i].enabled = false;
        }
    }

}
