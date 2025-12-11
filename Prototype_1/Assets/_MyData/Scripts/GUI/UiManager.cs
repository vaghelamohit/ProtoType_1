using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    public TextMeshProUGUI pairMatchedCount;
    public TextMeshProUGUI currentScore;

    public GameObject homeMenu;

    void Start()
    {
        homeMenu.SetActive(true);
    }

    public void StartGame()
    {
        homeMenu.SetActive(false);
        PairGamePlayManager.Instance.StartGame();
    }
    public void BackToHome()
    {
        homeMenu.SetActive(true);
    }
    public void UpdateScoreUI(int score)
    {
        if (currentScore != null)
            currentScore.text = score.ToString();
    }

    public void UpdatePairMatchedUI(int currentMatches, int totalMatchesNeeded)
    {
        if (pairMatchedCount != null)
            pairMatchedCount.text = currentMatches + "/" + totalMatchesNeeded;
    }
}
