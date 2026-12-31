using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public GameObject[] buttonList;

    public void HideButton()
    {
        SetButtonScale(Vector3.zero);
    }

    public void AppearButton()
    {
        SetButtonScale(new Vector3(2, 2, 2));
    }

    private void SetButtonScale(Vector3 scale)
    {
        if (buttonList == null) return;
        foreach (GameObject button in buttonList)
        {
            if (button != null && button.transform.localScale != scale)
                button.transform.localScale = scale;
        }
    }
}
