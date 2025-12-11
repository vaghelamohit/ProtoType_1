using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
public class Card : MonoBehaviour
{
    [Header("References")]
    public Image frontImage;
    public GameObject frontRoot;
    public GameObject backRoot;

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
        frontRoot.SetActive(true);
        backRoot.SetActive(false);
        // TODO: add flip animation if needed
    }

    public void Hide()
    {
        if (IsMatched) return;
        IsRevealed = false;
        frontRoot.SetActive(false);
        backRoot.SetActive(true);
    }

    public void SetMatched()
    {
        IsMatched = true;
        IsRevealed = true;
        // Optionally disable collider / interaction
    }

    public void HideImmediate()
    {
        IsRevealed = false;
        frontRoot.SetActive(false);
        backRoot.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsMatched) return;
        OnCardClicked?.Invoke(this);
    }
}
