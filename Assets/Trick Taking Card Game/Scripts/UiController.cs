using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiController : MonoBehaviour
{
    public static UiController instance;
    public Button nextButton;
    public TextMeshProUGUI nextButtonText;
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI trumpCardText;
    public TextMeshProUGUI roundCompleteText;
    public TextMeshProUGUI player0Point;
    public TextMeshProUGUI player0Trick;
    public TextMeshProUGUI player1Point;
    public TextMeshProUGUI player1Trick;
    public Image dockBG0;
    public Image dockBG1;
    public Button quitButton;
    int leaderIndex = 0;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        nextButton.onClick.AddListener(NextRound);
        quitButton.onClick.AddListener(QuitGame);
    }
    void QuitGame()
    {
        Application.Quit();
    }

    public void RoundComplete(int nextLeaderIndex, int winnerIndex)
    {
        leaderIndex = nextLeaderIndex;
        roundCompleteText.gameObject.SetActive(true);
        roundCompleteText.text = "Round Complete" + " \n Winner is Player " + (leaderIndex + 1);
        nextButton.gameObject.SetActive(true);
        DisableUIOnRoundComplete();
        if (winnerIndex == 0)
        {
            dockBG0.transform.localScale = Vector3.one;
            dockBG0.transform.DOPunchScale(Vector3.one * 0.5f, 0.5f, 5, 1);
        }
        else
        {
            dockBG1.transform.localScale = Vector3.one;
            dockBG1.transform.DOPunchScale(Vector3.one * 0.5f, 0.5f, 5, 1);
        }

    }
    void NextRound()
    {
        LevelManager.instance.ReDeal(leaderIndex); 
        nextButton.gameObject.SetActive(false); 
        roundCompleteText.gameObject.SetActive(false);
        EnableUIOnNextComplete();
    }

    public void LevelComplete(int winnerIndex)
    {
        InputManager.instance.DisableInput();
        roundCompleteText.gameObject.SetActive(true);
        roundCompleteText.text = "Level Complete" + "\n Winner is Player " + (winnerIndex + 1);
        DisableUIOnRoundComplete();
        nextButton.gameObject.SetActive(true);
        nextButtonText.text = "Restart";
        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(RestartLevel);
    }
    void RestartLevel()
    {
        SceneManager.LoadScene(0);
    }
    public void PointUpdate(int point0, int point1)
    {
        player0Point.text = "Point: " + point0;
        player1Point.text = "Point: " + point1;
    }
    public void TrickUpdate(int trick0, int trick1)
    {
        player0Trick.text = "Tricks: " + trick0;
        player1Trick.text = "Tricks: " + trick1;
    }
    public void TurnText(int playerIndex)
    {
        turnText.text = "Player " + (playerIndex + 1) + "'s Turn";
    }
    public void TrumpCardText(string cardName)
    {
        trumpCardText.text = "Trump Card: " + cardName;
    }
    void DisableUIOnRoundComplete()
    {
        turnText.gameObject.SetActive(false);
        trumpCardText.gameObject.SetActive(false);
        player0Point.gameObject.SetActive(false);
        player0Trick.gameObject.SetActive(false);
        player1Point.gameObject.SetActive(false);
        player1Trick.gameObject.SetActive(false);
    }
    void EnableUIOnNextComplete()
    {
        turnText.gameObject.SetActive(true);
        trumpCardText.gameObject.SetActive(true);
        player0Point.gameObject.SetActive(true);
        player0Trick.gameObject.SetActive(true);
        player1Point.gameObject.SetActive(true);
        player1Trick.gameObject.SetActive(true);
    }
    public void EffectOnTrickWin(int winnerIndex)
    {
        if (winnerIndex == 0)
        {
            player0Trick.transform.localScale = Vector3.one;
            player0Trick.transform.DOPunchScale(Vector3.one * 0.5f, 0.5f, 5, 1);
        }
        else
        {
            player1Trick.transform.localScale = Vector3.one;
            player1Trick.transform.DOPunchScale(Vector3.one * 0.5f, 0.5f, 5, 1);
        }
    }
}
