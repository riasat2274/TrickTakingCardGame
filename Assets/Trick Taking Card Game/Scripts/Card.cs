using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Card : MonoBehaviour
{
    public Suit suit;
    public Rank rank;
    public Sprite image;
    public int GetValue => (int)rank;
    public Suit GetSuit => suit;
    public Player cardOwner;
    public Card(Suit suit, Rank rank)
    {
        this.suit = suit;
        this.rank = rank;
    }
    void Start()
    {
        ShowCard();
    }
    public void ShowCard()
    {
        GameObject sp = new GameObject("image");
        sp.transform.parent = transform;
        sp.transform.localPosition = Vector3.zero;
        sp.AddComponent<SpriteRenderer>();
        sp.GetComponent<SpriteRenderer>().sprite = image;
    }
    
}
