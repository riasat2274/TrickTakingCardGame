using UnityEngine;
using UnityEngine.UI;

public class CardUi : MonoBehaviour
{
    public Sprite flippedCard;
    public Card card;
    private Button button;
    private Image Image;

    public void EnableButton() { button.interactable = true; Image.sprite = card.image; }
    public void DisableButton() { button.interactable = false; Image.sprite = flippedCard; }
    private void Awake()
    {
        button = GetComponent<Button>();
        Image = GetComponent<Image>();
    }
    void Start()
    {
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        button.interactable = false;
        LevelManager.instance.OnCardPlayed(card);
        gameObject.SetActive(false);
    }
    public void SetCard(Card _card) { card = _card; Image.sprite = card.image; }
    
}
