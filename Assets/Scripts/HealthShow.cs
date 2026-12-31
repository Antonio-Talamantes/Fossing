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

    private string playerText;
    private string enemyText;
    private int lastPlayerHp;
    private int lastEnemyHp;

    private void Start()
    {
        if (pc == null) pc = GameObject.FindObjectOfType<PlayerController>();
        if (buttonH == null) buttonH = GameObject.FindObjectOfType<ButtonHandler>();
        if (eh == null) eh = FindLabel("bad guy");
        if (ph == null) ph = FindLabel("h");
    }

    private static Text FindLabel(string objectName)
    {
        GameObject label = GameObject.Find(objectName);
        return label == null ? null : label.GetComponent<Text>();
    }

    void Update()
    {
        if (pc == null || buttonH == null) return;

        isNotShowing2 = pc.onOverWorld;
        myTurn = buttonH.yourTurn;
        on();
        healthBb();
    }

    public void on()
    {
        if (image == null) return;
        Vector3 scale = isNotShowing2 ? Vector3.zero : Vector3.one;
        if (image.transform.localScale != scale) image.transform.localScale = scale;
    }

    public void healthBb()
    {
        if (myTurn && pc != null)
            UpdateLabel(ph, pc.playerHp, ref lastPlayerHp, ref playerText);
        else if (!myTurn && buttonH != null)
            UpdateLabel(eh, buttonH.total, ref lastEnemyHp, ref enemyText);
    }

    private static void UpdateLabel(Text label, int hp, ref int previous, ref string display)
    {
        if (label == null) return;
        if (display == null || previous != hp)
        {
            previous = hp;
            display = " " + hp;
        }
        if (label.text != display) label.text = display;
    }
}
