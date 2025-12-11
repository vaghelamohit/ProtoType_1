using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "LevelConfig", menuName = "PairMatch/Pair Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("Board Settings")]
    public int rows = 3;
    public int columns = 4;
    public List<CardData> availableCards;
    [Header("Gameplay Rules")]
    public float revealTimeOnStart = 0f; // 0 = no preview
    public float mismatchHideDelay = 0.5f;
    [Header("Scoring")]
    public int scorePerMatch = 10;
    public int scorePenaltyMismatch = -2;
}
