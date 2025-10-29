using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
    [SerializeField] private GameObject _cardPrefab;
    [SerializeField] private List<GameObject> _initialCards;

    private void Start()
    {
        _initialCards ??= new List<GameObject>();

        for (int i = 0; i < 52; i++)
        {
            GameObject newCard = Instantiate(_cardPrefab, transform);
            newCard.name = $"Card_{i + 1}";
            newCard.transform.localPosition = new Vector2(0f, 0f);
            if (newCard.TryGetComponent<SpriteRenderer>(out var sr))
            {
                sr.sortingOrder = i;
            }
            _initialCards.Add(newCard);
        }

        UpdateVisibleCards();
    }

    internal void TakeTopCard(Card card)
    {
        _initialCards.Remove(card.gameObject);

        UpdateVisibleCards();
    }

    private void UpdateVisibleCards()
    {
        for (int i = 0; i < _initialCards.Count; i++)
        {
            int lastIndex = _initialCards.Count - 1;
            bool isVisible = i >= _initialCards.Count - 4; 
            bool isTop = i == lastIndex;

            _initialCards[i].SetActive(isVisible);

            Card cardComponent = _initialCards[i].GetComponent<Card>();
            cardComponent.SetAsTopCard(isTop);
            cardComponent.SetCurrentStack(_initialCards, i);

            Vector3 pos = new(0f, 0f, 0f);
            if (isTop) pos.y += 0.1f; 
            _initialCards[i].transform.localPosition = pos;

            if (_initialCards[i].TryGetComponent<SpriteRenderer>(out var sr))
            {
                sr.sortingOrder = i;
            }
        }
    }
}
