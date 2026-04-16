using UnityEngine;

public class GameOverPopUp : MonoBehaviour
{
    public void Home_Btn_Click()
    {
        GameManager.Inst.StartCoroutine(GameManager.Inst.LeaveRoomAndLoadHome());
    }
}