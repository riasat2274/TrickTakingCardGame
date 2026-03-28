using System.Collections.Generic;
using UnityEngine;

public class PlayerVisualizer : MonoBehaviour
{
    public GameObject cardPrefab;
    public Player Player { get; set; }

    List<CardUi> cards;
    void Start()
    {
        
    }
    public void InitializeCards(Player _player)
    {
        if(transform.childCount > 0)
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }
        Player = _player;
        cards = new List<CardUi>();
        foreach (Card card in Player.cardsInHand)
        {
            GameObject cc = Instantiate(cardPrefab, transform.position, Quaternion.identity, transform);
            cards.Add(cc.GetComponent<CardUi>());
            cc.GetComponent<CardUi>().SetCard(card);
        }        
    }
    
    public void DisableAllCards()
    {
        foreach (CardUi card in cards)
        {
            card.DisableButton();
        }
    }
    public void EnableAllCards()
    {
        foreach (CardUi card in cards)
        {
            card.EnableButton();
        }
    }
}
