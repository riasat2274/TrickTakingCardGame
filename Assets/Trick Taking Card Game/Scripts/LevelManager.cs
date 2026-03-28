using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    private void Awake()
    {
        instance = this;
    }
    public CardDeck cardDeck;
    int playerCount = 2;
    public List<PlayerVisualizer> playerVisualizers;
    public List<Image> TrickDock;

    [Header("Debug : ")]

    [SerializeField] int tricksPlayed = 0;
    [SerializeField] List<Player> players;

    private void Start()
    {
        InitializePlayers();
    }
    [ContextMenu("InitializePlayers")]
    public void InitializePlayers()
    {
        List<Card> shuffledCards = cardDeck.GetShuffledCards();
        players = new List<Player>();
        for (int i = 0; i < playerCount; i++)
        {
            Player player = new Player();
            player.name = "Player " + (i + 1);
            player.cardsInHand = new List<Card>();
            player.state = playerState.initializing;
            players.Add(player);
        }
        List<List<Card>> playerHands = new List<List<Card>>();

        List<Card> player1Hand = new List<Card>();
        List<Card> player2Hand = new List<Card>();
        int dealingCount = 10;
        bool isEven = true;
        while (dealingCount > 0)
        {
            if(isEven)
            {
                player1Hand.Add(shuffledCards[0]);
                shuffledCards.RemoveAt(0);
                isEven = false;
            }
            else
            {
                player2Hand.Add(shuffledCards[0]);
                shuffledCards.RemoveAt(0);
                isEven = true;
            }
                dealingCount--;
        }
        playerHands.Add(player1Hand);
        playerHands.Add(player2Hand);

        foreach (Player player in players)
        {
            player.cardsInHand = playerHands[0];
            playerHands.RemoveAt(0);
            player.score = 0;
            player.streak = 0;
        }
        //foreach (Player player in players)
        //{
        //    Debug.Log(player.name + " has :");
        //    foreach (Card card in player.cardsInHand)
        //    {
        //        Debug.Log("     -" + card.rank.ToString() + " of " + card.suit.ToString());
        //    }
        //}
        foreach (Player player in players)
        {
            player.state = playerState.waitingForPlayers;
        }
        
        UiController.instance.PointUpdate(players[0].totalPoint, players[1].totalPoint);
        UiController.instance.TrickUpdate(players[0].score, players[1].score);
        StartRound();
    }
    void StartRound()
    {
        StartCoroutine(LevelRoutine());
    }
    private Card playedCard = null;
    private Suit trumpSuit = Suit.Spades;
    [SerializeField] Card[] cardsPlayed;
    IEnumerator LevelRoutine()
    {
        trumpSuit = GetRandomSuit();
        UiController.instance.TrumpCardText(trumpSuit.ToString());
        int startingPlayerIndex = Random.Range(0, playerCount);
        
        yield return null;
        for (int k = 0; k < playerVisualizers.Count; k++)
        {
            playerVisualizers[k].InitializeCards(players[k]);
        }
        yield return null;
        // round loop
        while (!LevelComplete())
        {
            int leaderIndex = startingPlayerIndex;
            int followerIndex = 1 - leaderIndex;
            cardsPlayed = new Card[2];
            TrickDock[leaderIndex].enabled = false;
            TrickDock[followerIndex].enabled = false;
            // first player
            UiController.instance.TurnText(leaderIndex);
            playerVisualizers[leaderIndex].EnableAllCards();
            playerVisualizers[followerIndex].DisableAllCards();
            players[leaderIndex].state = playerState.playing;
            yield return StartCoroutine(TurnRoutine(players[leaderIndex]));
            cardsPlayed[leaderIndex] = playedCard;
            TrickDock[leaderIndex].sprite = playedCard.image;
            TrickDock[leaderIndex].enabled = true;
            
            yield return null;

            // second player
            UiController.instance.TurnText(followerIndex);
            playerVisualizers[followerIndex].EnableAllCards();
            playerVisualizers[leaderIndex].DisableAllCards();
            players[followerIndex].state = playerState.playing;
            yield return StartCoroutine(TurnRoutine(players[followerIndex]));
            cardsPlayed[followerIndex] = playedCard;
            TrickDock[followerIndex].sprite = playedCard.image;
            TrickDock[followerIndex].enabled = true;
            yield return null;
            

            // evaluation
            int winnerIndex = EvaluateTrick(leaderIndex, cardsPlayed[leaderIndex], cardsPlayed[followerIndex]);
            if(players[winnerIndex].score == players[winnerIndex].streak)
            {
                players[winnerIndex].score++;
                players[winnerIndex].streak++;
            }
            else
                players[winnerIndex].score++;

            Debug.Log("Winner Index: " + winnerIndex);
            tricksPlayed++;
            UiController.instance.TrickUpdate(players[0].score, players[1].score);
            UiController.instance.EffectOnTrickWin(winnerIndex);
            playerVisualizers[followerIndex].DisableAllCards();
            playerVisualizers[leaderIndex].DisableAllCards();
            yield return new WaitForSeconds(0.5f);
            // display winner time
            // clear player cards
            startingPlayerIndex = winnerIndex;

            if (tricksPlayed >= 5)
            {
                ScoreRound();
                // update UI
                TrickDock[leaderIndex].enabled = false;
                TrickDock[followerIndex].enabled = false;
                if (!LevelComplete())
                {
                    yield return new WaitForSeconds(0.5f);
                    //ReDeal(startingPlayerIndex);
                    waitingForReDeal = true;
                    UiController.instance.RoundComplete(startingPlayerIndex, WinnerIndex());
                    while (waitingForReDeal)
                    {
                        yield return null;
                    }
                    yield break;
                }
            }
        }
        yield return null;
        Player winner;
        for (int i = 0; i < playerCount; i++)
        {
            if (players[i].score >= 5)
            {
                winner = players[i];
                break;
            }else
                Debug.Log("Players still playing");
        }
    }
    bool LevelComplete()
    {
        bool isComplete = false;
        int winnerIndex = 0;
        for (int i = 0; i < playerCount; i++)
        {
            if (players[i].totalPoint >= 5)
            {
                isComplete = true;
                winnerIndex = i;
                break;
            }
        }
        if(isComplete) UiController.instance.LevelComplete(winnerIndex);
        return isComplete;
    }
    bool cardWasPlayed = false;
    IEnumerator TurnRoutine(Player currentPlayer)
    {
        cardWasPlayed = false;
        playedCard = null;

        while (!cardWasPlayed)
            yield return null;

        currentPlayer.cardsInHand.Remove(playedCard);
        currentPlayer.state = playerState.waitingForPlayers;
        //UIManager.instance.DisableAllCards();
    }
    public void OnCardPlayed(Card card)
    {
        if (!cardWasPlayed)
        {
            playedCard = card;
            cardWasPlayed = true;
        }
    }
    int EvaluateTrick(int leaderIndex, Card leaderCard, Card followerCard)
    {
        int followerIndex = 1 - leaderIndex;

        bool leaderTrump = leaderCard.suit == trumpSuit;
        bool followerTrump = followerCard.suit == trumpSuit;
        Debug.Log("leader card: " + leaderCard.rank + leaderCard.suit);
        Debug.Log("follower card: " + followerCard.rank + followerCard.suit);
        if (followerTrump && !leaderTrump) 
        {
            Debug.Log("Follower trump card");
            return followerIndex; 
        }

        if (leaderTrump && !followerTrump)
        {
            Debug.Log("learder trump card");
            return leaderIndex; 
        }

        if (leaderTrump && leaderTrump)
        {
            Debug.Log("Both trump card check rank");
            return leaderCard.rank > followerCard.rank ? leaderIndex : followerIndex; 
        }

        if (leaderCard.suit == followerCard.suit)
        {
            Debug.Log("Same suit check rank");
            return leaderCard.rank > followerCard.rank ? leaderIndex : followerIndex; 
        }

        if (leaderCard.suit != followerCard.suit)
        {
            Debug.Log("Different suit check rank");
            return leaderCard.rank > followerCard.rank ? leaderIndex : followerIndex; 
        }

        // leader wins if ranks equal
        return leaderIndex;
    }
    void ScoreRound()
    {
        
        if (players[0].score > players[1].score)
        {
            players[0].totalPoint ++;
            if (players[0].streak >= 5) players[0].totalPoint ++;
        }
        else
        {
            players[1].totalPoint ++;
            if (players[1].streak >= 5) players[1].totalPoint ++;
        }
        UiController.instance.PointUpdate(players[0].totalPoint, players[1].totalPoint);
    }
    bool waitingForReDeal = true;
    public void ReDeal(int leaderIndex)
    {
        waitingForReDeal = false;
        List<Card> shuffledCards = cardDeck.GetShuffledCards();

        List<Card> p1Hand = new List<Card>();
        List<Card> p2Hand = new List<Card>();
        int count = 10; 
        bool even = true;
        while (count > 0)
        {
            if (even) { p1Hand.Add(shuffledCards[0]); even = false; }
            else { p2Hand.Add(shuffledCards[0]); even = true; }
            shuffledCards.RemoveAt(0);
            count--;
        }

        players[0].cardsInHand = p1Hand;
        players[1].cardsInHand = p2Hand;

        
        trumpSuit = GetRandomSuit();
        UiController.instance.TrumpCardText(trumpSuit.ToString());
        // Reset trick counts
        foreach (Player p in players) 
        { 
            p.score = 0; 
            p.streak = 0; 
        }
        tricksPlayed = 0;
        UiController.instance.TrickUpdate(players[0].score, players[1].score);

        StartRound();
    }
    Suit GetRandomSuit()
    {
        int rand = Random.Range(0, 4);
        Suit suit = Suit.Hearts;
        switch (rand)
        {
            case 0:
                suit = Suit.Hearts;
                break;
            case 1:
                suit = Suit.Diamonds;
                break;
            case 2:
                suit = Suit.Clubs;
                break;
            case 3:
                suit = Suit.Spades;
                break;       
        }


        return suit;
    }
    int WinnerIndex()
    {
        if (players[0].totalPoint > players[1].totalPoint) return 0;
        else return 1;
    }
}
