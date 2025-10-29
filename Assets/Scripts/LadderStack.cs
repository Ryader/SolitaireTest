using System.Collections.Generic;
using UnityEngine;

public class LadderStack : MonoBehaviour
{
    [SerializeField] private List<GameObject> _Lstack1, _Lstack2, _Lstack3, _Lstack4;
    [SerializeField] private List<Transform> _LstackPoint = new();

    private List<List<GameObject>> _allStacks;

    private void Awake()
    {
        _allStacks = new List<List<GameObject>> { _Lstack1, _Lstack2, _Lstack3, _Lstack4 };
    }

    private void Start()
    {
        InitializeStackReferences();
        foreach (var stack in _allStacks)
        {
            UpdateInteractableCards(stack);
        }
    }

    private void InitializeStackReferences()
    {
        for (int stackIndex = 0; stackIndex < _allStacks.Count; stackIndex++)
        {
            List<GameObject> stack = _allStacks[stackIndex];
            for (int cardIndex = 0; cardIndex < stack.Count; cardIndex++)
            {
                if (stack[cardIndex].TryGetComponent<Card>(out var cardComponent))
                {
                    cardComponent.SetCurrentStack(stack, cardIndex);
                }
            }
        }
    }

    internal bool TryAddCard(GameObject card)
    {
        for (int i = 0; i < _LstackPoint.Count; i++)
        {
            float distance = Vector2.Distance(card.transform.position, _LstackPoint[i].position);
            if (distance < 1f)
            {
                List<GameObject> targetStack = _allStacks[i];
                Card cardComp = card.GetComponent<Card>();
                List<GameObject> movingCards = cardComp.GetGroupBelow();

                RemoveFromOldStack(movingCards);

                for (int j = 0; j < movingCards.Count; j++)
                {
                    GameObject c = movingCards[j];
                    c.transform.SetParent(_LstackPoint[i]);
                    Vector3 pos = _LstackPoint[i].position;
                    pos.y += targetStack.Count * -0.5f;
                    c.transform.position = pos;

                    targetStack.Add(c);

                    if (c.TryGetComponent<SpriteRenderer>(out var sr))
                    {
                        sr.sortingOrder = targetStack.Count - 1;
                    }

                    Card cardComponent = c.GetComponent<Card>();
                    cardComponent.SetCurrentStack(targetStack, targetStack.Count - 1);
                }
                UpdateInteractableCards(targetStack);
                return true;
            }
        }
        return false;
    }

    private void RemoveFromOldStack(List<GameObject> movingCards)
    {
        foreach (var stack in _allStacks)
        {
            bool removedAny = false;
            foreach (var c in movingCards)
            {
                if (stack.Remove(c))
                {
                    removedAny = true;
                }
            }
            if (removedAny)
            {
                UpdateStackIndices(stack);
                UpdateInteractableCards(stack);
            }
        }
    }

    private void UpdateStackIndices(List<GameObject> stack)
    {
        for (int idx = 0; idx < stack.Count; idx++)
        {
            if (stack[idx].TryGetComponent<Card>(out var comp))
            {
                comp.SetCurrentStack(stack, idx);
            }
        }
    }

    private void UpdateInteractableCards(List<GameObject> stack)
    {
        int visibleFromEnd = 3;
        int start = Mathf.Max(0, stack.Count - visibleFromEnd);
        for (int idx = 0; idx < stack.Count; idx++)
        {
            bool interactable = idx == 0 || idx >= start;
            if (stack[idx].TryGetComponent<Card>(out var comp))
            {
                comp.SetAsTopCard(interactable);
            }
        }
    }

    internal void RemoveCardFromStack(GameObject card)
    {
        foreach (var stack in _allStacks)
        {
            if (stack.Remove(card))
            {
                UpdateStackIndices(stack);
                UpdateInteractableCards(stack);
                return;
            }
        }
    }
}
