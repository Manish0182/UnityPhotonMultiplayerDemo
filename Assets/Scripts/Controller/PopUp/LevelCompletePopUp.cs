using TMPro;
using UnityEngine;

public class LevelCompletePopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statusTxt;

    public void Home_Btn_Click()
    {
        GameManager.Inst.StartCoroutine(GameManager.Inst.LeaveRoomAndLoadHome());
    }

    internal void SetStatus(string status)
    {
        statusTxt.text = status;
    }
}