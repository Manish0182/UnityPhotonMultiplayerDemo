using System.Collections;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class Launcher : MonoBehaviourPunCallbacks
{
    internal static int MyDeviceId;

    public void ConnectToPhoton()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("Connecting To Photon...");
    }

    public override void OnConnectedToMaster()
    {
        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("Connected to Master Server");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("Joined Lobby");
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("No room found, creating new room");
        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 2 });
    }

    public override void OnJoinedRoom()
    {
        MyDeviceId = PhotonNetwork.CurrentRoom.PlayerCount;
        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("Joined Room Successfully!");

        if (PhotonNetwork.CurrentRoom.PlayerCount == 2)
        {
            StartCoroutine(StartGame());
            return;
        }

        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("Waiting for other player...\nJoined Player : 1/2");
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2) StartCoroutine(StartGame());
    }

    private static IEnumerator StartGame()
    {
        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
        FindAnyObjectByType<FindPlayerPopUp>()?.UpdateStatus("Both players connected. Starting game!");

        yield return new WaitForSeconds(1f);
        GameManager.Inst.ShowScreen(GeneralDataManager.Screens.GamePlay);
        GameManager.HidePopUp();

        yield return new WaitForFixedUpdate();
        var spawnPos = new Vector3(Random.Range(-5f, 5f), 0, PhotonNetwork.LocalPlayer.ActorNumber == 1 ? 0 : 25);
        PhotonNetwork.Instantiate("Player", spawnPos, Quaternion.identity);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        if (GameManager.Inst.IsGameComplete) return;
        GameManager.Inst.ShowPopUp(GeneralDataManager.PopUp.LevelComplete);
        FindAnyObjectByType<LevelCompletePopUp>()?.SetStatus("Enemy Leave Room\nYou Won Game!");
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        if (GameManager.Inst.IsGameComplete) return;
        GameManager.Inst.StartCoroutine(GameManager.Inst.LeaveRoomAndLoadHome());
    }
}