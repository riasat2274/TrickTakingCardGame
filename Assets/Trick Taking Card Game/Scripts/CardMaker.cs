using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class CardMaker : MonoBehaviour
{
    public List<Card> cards = new List<Card>();
    void Start()
    {
        
    }

    public void MakeCards()
    {
        cards.Clear();
        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
            {
                Card card = new Card(suit, rank);
                cards.Add(card);
            }
        }

        foreach (Card card in cards)
        {
            GameObject cc = new GameObject(card.rank.ToString() +  " of " + card.suit.ToString());
            cc.AddComponent<Card>();
            Card newCard = cc.GetComponent<Card>();
            newCard.suit = card.suit;
            newCard.rank = card.rank;
        }
    }
}
#if UNITY_EDITOR
[CustomEditor(typeof(CardMaker))]
public class CardMakerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector(); // Draw normal variables

        CardMaker script = (CardMaker)target;
        if (GUILayout.Button("Create cards"))
        {
            script.MakeCards();
        }
    }
}
#endif