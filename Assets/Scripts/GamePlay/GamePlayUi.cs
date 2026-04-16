using UnityEngine;
using TMPro;
using Photon.Pun;

public class GamePlayUi : MonoBehaviourPun
{
    public static GamePlayUi Inst;
    [SerializeField] private TextMeshProUGUI myHealthText, enemyHealthText;
    public Joystick joystick;

    private void Awake()
    {
        Inst = this;
#if UNITY_EDITOR || UNITY_STANDALONE
        joystick.gameObject.SetActive(false);
#else
        joystick.gameObject.SetActive(true);
#endif
    }

    [PunRPC]
    public void SyncHealth(int actorNumber, int health)
    {
        if (actorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            myHealthText.text = "My Health: " + health;
        }
        else
        {
            enemyHealthText.text = "Enemy Health: " + health;
        }
    }

    [PunRPC]
    public void OnPlayerDied(int deadActorNumber)
    {
        GameManager.Inst.IsGameComplete = true;
        GameManager.Inst.ShowPopUp(deadActorNumber == PhotonNetwork.LocalPlayer.ActorNumber
            ? GeneralDataManager.PopUp.GameOver
            : GeneralDataManager.PopUp.LevelComplete);

        FindAnyObjectByType<LevelCompletePopUp>()?.SetStatus("You Won Game!");
    }
}