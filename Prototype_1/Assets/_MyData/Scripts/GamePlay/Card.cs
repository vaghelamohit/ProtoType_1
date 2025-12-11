using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
public class Card : MonoBehaviour, IPointerClickHandler
{
    [Header("References")]
    public Image frontImage;
    public GameObject frontCard;
    public GameObject backCard;

    public CardData Data { get; private set; }
    public bool IsRevealed { get; private set; }
    public bool IsMatched { get; private set; }

    public Action<Card> OnCardClicked;  // Assigned by BoardManager or GameManager

    public void Setup(CardData data)
    {
        Data = data;
        frontImage.sprite = data.frontSprite;
        HideImmediate();
        IsMatched = false;
    }

    public void Reveal()
    {
        if (IsMatched) return;
        IsRevealed = true;
        frontCard.SetActive(true);
        backCard.SetActive(false);

    }

    public void Hide()
    {
        if (IsMatched) return;
        IsRevealed = false;
        frontCard.SetActive(false);
        backCard.SetActive(true);
    }

    public void SetMatched()
    {
        IsMatched = true;
        IsRevealed = true;

    }

    public void HideImmediate()
    {
        IsRevealed = false;
        frontCard.SetActive(false);
        backCard.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsMatched) return;
        OnCardClicked?.Invoke(this);
    }
}
