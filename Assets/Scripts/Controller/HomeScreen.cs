using UnityEngine;

public class HomeScreen : MonoBehaviour
{
    public void Play_Btn_Click()
    {
        GameManager.Inst.ShowPopUp(GeneralDataManager.PopUp.PlayerFind);
    }
}