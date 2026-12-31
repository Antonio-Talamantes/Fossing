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
        foreach (GameObject button in buttonList)
        {
            button.transform.localScale = scale;
        }
    }
}
