using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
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
    public RectTransform boardArea;
    public GridLayoutGroup grid;
    public Card cardPrefab;
    public Vector2 maxCellSize = new Vector2(200, 200);
    public Vector2 minCellSize = new Vector2(20, 20);
    [HideInInspector]
    public List<Card> allCards = new List<Card>();


    public void CreateBoard(LevelConfig config, System.Action<Card> onCardClicked)
    {
        int rows = config.rows;
        int columns = config.columns;

        int totalSlots = rows * columns;
        if (totalSlots % 2 != 0) return;

        SetGridLayOut(rows, columns);
        ClearBoard();
        List<CardData> selectedPairs = GeneratePairs(config, totalSlots);
        Shuffle(selectedPairs);

        for (int i = 0; i < totalSlots; i++)
        {
            Card card = Instantiate(cardPrefab, grid.transform);
            card.Setup(selectedPairs[i]);
            card.OnCardClicked = onCardClicked;

            RectTransform rt = card.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
            }
            allCards.Add(card);
        }
    }
    void ClearBoard()
    {
        for (int i = grid.transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(grid.transform.GetChild(i).gameObject);

        allCards.Clear();
    }

    List<CardData> GeneratePairs(LevelConfig config, int totalSlots)
    {
        int pairCount = totalSlots / 2;
        var result = new List<CardData>();
        for (int i = 0; i < pairCount; i++)
        {
            var data = config.availableCards[i % config.availableCards.Count];
            result.Add(data);
            result.Add(data);
        }
        return result;
    }


    void SetGridLayOut(int rows, int columns)
    {
        Rect rect = boardArea.rect;

        float width = rect.width - grid.padding.left - grid.padding.right;
        float height = rect.height - grid.spacing.y - grid.padding.bottom;

        float cellWidth = (width - grid.spacing.x * (columns - 1)) / columns;
        float cellHeight = (height - grid.spacing.y * (rows - 1)) / rows;

        float cellSize = Mathf.Floor(Mathf.Min(cellWidth, cellHeight));

        float minSize = Mathf.Min(minCellSize.x, minCellSize.y);
        float maxSize = Mathf.Min(maxCellSize.x, maxCellSize.y);

        cellSize = Mathf.Clamp(cellSize, minSize, maxSize);

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.cellSize = new Vector2(cellSize, cellSize);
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
