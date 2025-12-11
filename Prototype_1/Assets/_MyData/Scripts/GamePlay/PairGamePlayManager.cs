using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PairGamePlayManager : MonoBehaviour
{
    public static PairGamePlayManager Instance;
    [Header("References")]
    public BoardManager boardManager;
    [Header("Config")]
    public LevelConfig config;
    public UiManager uiManager;
    public GameState CurrentState { get; private set; }
    private Card firstSelected;
    private Card secondSelected;
    private bool inputLocked;

    private int totalMatchesNeeded;
    private int currentMatches;
    private int score;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {

        StartGame();
    }
    public void StartGame()
    {
        CurrentState = GameState.Preparing;
        score = 0;
        currentMatches = 0;
        boardManager.CreateBoard(config, OnCardClicked);
        totalMatchesNeeded = (config.rows * config.columns) / 2;
        uiManager.UpdateScoreUI(score);
        uiManager.UpdatePairMatchedUI(currentMatches, totalMatchesNeeded);
        if (config.revealTimeOnStart > 0)
        {
            StartCoroutine(PreviewRoutine());
        }
        else
        {
            CurrentState = GameState.Playing;
        }
    }
    IEnumerator PreviewRoutine()
    {

        foreach (var card in boardManager.allCards)
            card.Reveal();
        yield return new WaitForSeconds(config.revealTimeOnStart);
        foreach (var card in boardManager.allCards)
            card.Hide();
        CurrentState = GameState.Playing;
    }
    IEnumerator CheckMatchRoutine()
    {
        // Check match
        if (firstSelected.Data.id == secondSelected.Data.id)
        {
            // Matched
            Debug.Log("Matched");
            firstSelected.SetMatched();
            secondSelected.SetMatched();
            currentMatches++;
            score += config.scorePerMatch;
            uiManager.UpdateScoreUI(score);
            uiManager.UpdatePairMatchedUI(currentMatches, totalMatchesNeeded);
            // Check win
            if (currentMatches >= totalMatchesNeeded)
            {
                Debug.Log("you Win");
                GameCompleted();
            }
        }
        else
        {
            Debug.Log("Not Matched");
            score += config.scorePenaltyMismatch;
            uiManager.UpdateScoreUI(score);
            firstSelected.ShakeMismatch();
            secondSelected.ShakeMismatch();
            yield return new WaitForSeconds(config.mismatchHideDelay);
            firstSelected.Hide();
            secondSelected.Hide();
        }

        firstSelected = null;
        secondSelected = null;
        inputLocked = false;
    }

    void GameCompleted()
    {
        CurrentState = GameState.Completed;
    }

    public void RestartGame()
    {
        StartGame();
    }
    void OnCardClicked(Card card)
    {
        if (CurrentState != GameState.Playing || inputLocked)
            return;

        if (card == firstSelected || card.IsRevealed)
            return;

        card.Reveal();

        if (firstSelected == null)
        {
            firstSelected = card;
        }
        else
        {
            secondSelected = card;
            inputLocked = true;
            StartCoroutine(CheckMatchRoutine());
        }
    }

}
