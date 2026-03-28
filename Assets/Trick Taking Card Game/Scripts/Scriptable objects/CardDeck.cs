using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



[CreateAssetMenu(fileName = "CardDeck", menuName = "TrickTakingGame/CardDeck", order = 1)]
public class CardDeck : ScriptableObject
{
    public List<Card> cards;
    
    public List<Card> GetShuffledCards() 
    { 
        List<Card> shuffledCards = new List<Card>();
        for (int i = 0; i < cards.Count; i++) {
            shuffledCards.Add(cards[i]);
        }

        shuffledCards = shuffledCards.OrderBy(x => Guid.NewGuid()).ToList();
        return shuffledCards;
    }  

}


public enum Suit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}
public enum Rank
{
    Nine = 9,
    Ten = 10,
    Jack = 11,
    Queen = 12,
    King = 13,
    Ace = 14
}
[System.Serializable]
public class Player
{
    public string name;
    public int score = 0;
    public int streak = 0;
    public int totalPoint = 0;
    public playerState state = playerState.initializing;
    public List<Card> cardsInHand;
}
[System.Serializable]
public enum playerState
{
    initializing,
    waitingForPlayers,
    playing,
    finished
}