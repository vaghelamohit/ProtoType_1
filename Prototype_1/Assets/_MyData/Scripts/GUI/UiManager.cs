using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    public TextMeshProUGUI pairMatchedCount;
    public TextMeshProUGUI currentScore;
    public TMP_Dropdown dropdownLevelSelect;

    public GameObject homeMenu;

    void Start()
    {
        homeMenu.SetActive(true);
    }

    public void StartGame()
    {
        int idx = dropdownLevelSelect != null ? dropdownLevelSelect.value : 0;
        idx = Mathf.Clamp(idx, 0, PairGamePlayManager.Instance.levels.Count - 1);
        homeMenu.SetActive(false);
        PairGamePlayManager.Instance.StartGame(idx);
    }

    public void BackToHome()
    {
        homeMenu.SetActive(true);
    }
    void PopulateDropdown()
    {
        if (dropdownLevelSelect == null || dropdownLevelSelect == null) return;
        dropdownLevelSelect.ClearOptions();
        List<string> options = new List<string>();
        for (int i = 0; i < PairGamePlayManager.Instance.levels.Count; i++)
        {
            var cfg = PairGamePlayManager.Instance.levels[i];
            string name = string.IsNullOrEmpty(cfg.name) ? $"Level {i + 1}" : cfg.name;
            options.Add(name);
        }
        dropdownLevelSelect.AddOptions(options);
        dropdownLevelSelect.value = 0;
        dropdownLevelSelect.RefreshShownValue();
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
