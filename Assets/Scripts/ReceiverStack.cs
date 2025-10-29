using System.Collections.Generic;
using UnityEngine;

public class ReceiverStack : MonoBehaviour
{
    [SerializeField] private List<GameObject> _stack1, _stack2, _stack3, _stack4;
    [SerializeField] private List<Transform> _stackPoints = new();

    private List<List<GameObject>> _allStacks;
    private LadderStack _ladderStack;

    private void Awake()
    {
        _allStacks = new List<List<GameObject>> { _stack1, _stack2, _stack3, _stack4 };
        _ladderStack = FindAnyObjectByType<LadderStack>();
    }

    private void Start()
    {
        InitializeStackReferences();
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
        Card cardComp = card.GetComponent<Card>();
        if (cardComp.GetGroupBelow().Count > 1) return false;

        for (int i = 0; i < _stackPoints.Count; i++)
        {
            float distance = Vector2.Distance(card.transform.position, _stackPoints[i].position);
            if (distance < 1f)
            {
                List<GameObject> targetStack = _allStacks[i];

                RemoveFromOldStack(card);

                card.transform.SetParent(_stackPoints[i]);
                Vector3 pos = _stackPoints[i].position;
                card.transform.position = pos;

                targetStack.Add(card);
                
                if (card.TryGetComponent<SpriteRenderer>(out var sr))
                {
                    sr.sortingOrder = targetStack.Count - 1;
                }

                Card cardComponent = card.GetComponent<Card>();
                cardComponent.SetCurrentStack(targetStack, targetStack.Count - 1);
                cardComponent.SetAsTopCard(false);

                return true;
            }
        }
        return false;
    }

    private void RemoveFromOldStack(GameObject card)
    {
        foreach (var stack in _allStacks)
        {
            if (stack.Remove(card))
            {
                UpdateStackIndices(stack);
                return;
            }
        }
        
        if (_ladderStack != null)
        {
            _ladderStack.RemoveCardFromStack(card);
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
}
