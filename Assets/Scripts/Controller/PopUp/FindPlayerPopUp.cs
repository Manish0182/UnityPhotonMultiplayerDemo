using TMPro;
using UnityEngine;

public class FindPlayerPopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentStatusTxt;

    private void OnEnable()
    {
        currentStatusTxt.text = "Connecting To Photon...";
        FindAnyObjectByType<Launcher>()?.ConnectToPhoton();
    }

    internal void UpdateStatus(string msg)
    {
        currentStatusTxt.text = msg;
    }
}