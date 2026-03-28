using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    private void Awake()
    {
        instance = this;
    }
    bool inputEnabled = false;
    public void EnableInput() { inputEnabled = true; }
    public void DisableInput() { inputEnabled = false; }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

        }
        if (Input.GetMouseButton(0))
        {

        }
        if (Input.GetMouseButtonUp(0))
        {
            if(inputEnabled)
                TapCheck();
        }
    }

    void TapCheck()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 200))
        {
            if (hit.transform.CompareTag("card"))
            {
                Debug.Log(hit.transform.name);
                LevelManager.instance.OnCardPlayed(hit.transform.GetComponent<Card>());
            }
        }
    }
}
