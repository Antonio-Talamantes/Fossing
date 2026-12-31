using UnityEngine;

public class WinLoss : MonoBehaviour
{
    public GameObject lost;
    public GameObject winner;

    public PlayerController plyController;
    public TpBattle tpB;

    public bool trash;
    public bool toGud;

    void Start()
    {
        if (plyController == null) plyController = GameObject.FindObjectOfType<PlayerController>();
        if (tpB == null) tpB = GameObject.FindObjectOfType<TpBattle>();
    }

    void Update()
    {
        // Keep the last result visible after the player or encounter is destroyed.
        if (plyController != null) trash = plyController.die;
        if (tpB != null) toGud = tpB.op;

        SetPanelScale(lost, trash ? new Vector3(2, 1, 2) : Vector3.zero);
        SetPanelScale(winner, toGud ? new Vector3(4, 1, 4) : Vector3.zero);
    }

    private static void SetPanelScale(GameObject panel, Vector3 scale)
    {
        if (panel != null && panel.transform.localScale != scale)
            panel.transform.localScale = scale;
    }
}
