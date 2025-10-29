using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Card : MonoBehaviour
{
    private bool _isTopCard = false;
    private bool _isDragging = false;
    private Vector2 _offset;
    private List<GameObject> _currentStack;
    private int _stackIndex = -1;

    [SerializeField] private Deck _deck;
    [SerializeField] private ReceiverStack _receiverStack;
    [SerializeField] private LadderStack _ladderStack;

    private void Awake()
    {
        _deck = FindAnyObjectByType<Deck>();
        _receiverStack = FindAnyObjectByType<ReceiverStack>();
        _ladderStack = FindAnyObjectByType<LadderStack>();
    }

    internal void SetAsTopCard(bool isTop)
    {
        _isTopCard = isTop;
        GetComponent<Collider2D>().enabled = isTop;
    }

    internal void SetCurrentStack(List<GameObject> stack, int index)
    {
        _currentStack = stack;
        _stackIndex = index;
    }

    private bool CanBePicked()
    {
        if (_currentStack == null || _stackIndex == -1) return false;
        return _stackIndex == 0 || _stackIndex >= _currentStack.Count - 4;
    }

    private void Update()
    {
        if (!_isTopCard || !CanBePicked()) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (Physics2D.OverlapPoint(mouseWorldPos) == GetComponent<Collider2D>())
            {
                _isDragging = true;
                _offset = (Vector2)transform.position - mouseWorldPos;
                List<GameObject> groupCards = GetGroupBelow();
                for (int i = 0; i < groupCards.Count; i++)
                {
                    if (groupCards[i].TryGetComponent<SpriteRenderer>(out var sr))
                    {
                        sr.sortingOrder = 1000 + i;
                    }
                }
            }
        }

        if (_isDragging)
        {
            if (Input.GetMouseButton(0))
            {
                Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 newPosition = mouseWorldPos + _offset;

                List<GameObject> groupCards = GetGroupBelow();
                for (int i = 0; i < groupCards.Count; i++)
                {
                    Vector3 pos = newPosition;
                    pos.y += i * 0.1f;
                    groupCards[i].transform.position = pos;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                _isDragging = false;

                if (_receiverStack != null && _receiverStack.TryAddCard(gameObject))
                {
                    _deck.TakeTopCard(this);
                    return;
                }

                if (_ladderStack != null && _ladderStack.TryAddCard(gameObject))
                {
                    _deck.TakeTopCard(this);
                    return;
                }
                
                ReturnToOriginalPosition();
            }
        }
    }

    internal List<GameObject> GetGroupBelow()
    {
        List<GameObject> group = new();

        if (_currentStack == null || _stackIndex == -1)
        {
            group.Add(gameObject);
            return group;
        }

        if (_stackIndex == _currentStack.Count - 1)
        {
            group.Add(_currentStack[_stackIndex]);
            return group;
        }

        for (int i = _stackIndex; i < _currentStack.Count; i++)
        {
            if (_currentStack[i] != null)
            {
                group.Add(_currentStack[i]);
            }
        }

        return group;
    }

    private void ReturnToOriginalPosition()
    {
        if (_currentStack == null || _stackIndex == -1) return;
        
        List<GameObject> groupCards = GetGroupBelow();
        for (int i = 0; i < groupCards.Count; i++)
        {
            GameObject card = groupCards[i];
            Vector3 originalPos = _currentStack[_stackIndex + i].transform.position;
            card.transform.position = originalPos;
            if (card.TryGetComponent<SpriteRenderer>(out var sr))
            {
                sr.sortingOrder = _stackIndex + i;
            }
        }
    }
}
