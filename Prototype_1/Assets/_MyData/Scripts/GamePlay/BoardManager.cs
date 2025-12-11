using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum GameState
{
    None,
    Preparing,
    Playing,
    Paused,
    Completed
}
public class BoardManager : MonoBehaviour
{
    [Header("References")]
    public Transform boardRoot;
    public Card cardPrefab;
    [HideInInspector]
    public List<Card> allCards = new List<Card>();


    public void CreateBoard(LevelConfig config, System.Action<Card> onCardClicked)
    {
        ClearBoard();
        int totalSlots = config.rows * config.columns;
        if (totalSlots % 2 != 0)
        {
            Debug.LogError("PairMatch: Total slots must be even!");
            return;
        }
        List<CardData> selectedPairs = GeneratePairs(config, totalSlots);
        Shuffle(selectedPairs);
        for (int i = 0; i < totalSlots; i++)
        {
            var card = Instantiate(cardPrefab, boardRoot);
            card.Setup(selectedPairs[i]);
            card.OnCardClicked = onCardClicked;
            allCards.Add(card);
        }
    }
    void ClearBoard()
    {
        foreach (Transform t in boardRoot)
        {
            Destroy(t.gameObject);
        }
        allCards.Clear();
    }

    List<CardData> GeneratePairs(LevelConfig config, int totalSlots)
    {
        int pairCount = totalSlots / 2;
        var result = new List<CardData>();
        // Simple approach: just take first pairCount from availableCards
        for (int i = 0; i < pairCount; i++)
        {
            var data = config.availableCards[i % config.availableCards.Count];
            result.Add(data);
            result.Add(data); // add duplicate for pair
        }
        return result;
    }
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }
}
