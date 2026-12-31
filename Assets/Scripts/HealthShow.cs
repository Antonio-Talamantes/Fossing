using UnityEngine;
using UnityEngine.UI;

public class HealthShow : MonoBehaviour
{
    public Text eh;
    public Text ph;

    public Image image;

    public bool isNotShowing2;
    private bool myTurn;

    public ButtonHandler buttonH;
    public PlayerController pc;

    private void Start()
    {
        pc = GameObject.FindObjectOfType<PlayerController>();
        eh = GameObject.Find("bad guy").GetComponent<Text>();
        ph = GameObject.Find("h").GetComponent<Text>();
    }

    void Update()
    {
        isNotShowing2 = pc.onOverWorld;
        myTurn = buttonH.yourTurn;
        on();
        healthBb();
    }

    public void on()
    {
        image.transform.localScale = isNotShowing2 ? Vector3.zero : Vector3.one;
    }

    public void healthBb()
    {
        if (myTurn)
            ph.text = " " + pc.playerHp;
        else
            eh.text = " " + buttonH.total;
    }
}
