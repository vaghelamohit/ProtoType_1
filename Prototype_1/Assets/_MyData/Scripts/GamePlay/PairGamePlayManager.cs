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
    public GameState CurrentState { get; private set; }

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
        boardManager.CreateBoard(config, OnCardClicked);
    }
    void OnCardClicked(Card card)
    {
        card.Reveal();
    }

}
