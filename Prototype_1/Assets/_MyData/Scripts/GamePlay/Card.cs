using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using DG.Tweening;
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
    Tween flipTween;
    public void Setup(CardData data)
    {
        Data = data;
        frontImage.sprite = data.frontSprite;
        HideImmediate();
        IsMatched = false;
    }

    public void Reveal()
    {
        if (IsMatched || IsRevealed) return;
        Flip(true);
    }

    public void Hide()
    {
        if (IsMatched || !IsRevealed) return;
        Flip(false);
    }

    public void SetMatched()
    {
        IsMatched = true;
        IsRevealed = true;
        frontCard.SetActive(true);
        backCard.SetActive(false);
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
    void Flip(bool reveal)
    {
        if (flipTween != null) flipTween.Kill();
        flipTween = transform.DORotate(new Vector3(0, reveal ? 90 : -90, 0), 0.12f)
            .OnComplete(() =>
            {
                frontCard.SetActive(reveal);
                backCard.SetActive(!reveal);
                IsRevealed = reveal;
                transform.DORotate(Vector3.zero, 0.12f);
            });
    }
    public void ShakeMismatch()
    {
        transform.DOShakePosition(0.25f, 20f, 20, 90f);
    }
}
