using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;
using static GeneralDataManager;

public class GameManager : SingletonComponent<GameManager>
{
    [SerializeField] private GameObject launchScreen, homeScreen, gamePlayScreen;
    [SerializeField] private GameObject gameOverPopup, levelCompPopup, playerFindPopup;

    internal bool IsGameComplete;

    protected override void Awake()
    {
        ShowScreen(Screens.Launch);
    }

    public void ShowScreen(Screens screen)
    {
        if (ActiveScreen == screen) return;
        if (ActiveScreenObj) ActiveScreenObj.SetActive(false);
        ActiveScreen = screen;

        switch (screen)
        {
            case Screens.Launch:
                ActiveScreenObj = launchScreen;
                break;
            case Screens.Home:
                ActiveScreenObj = homeScreen;
                break;
            case Screens.GamePlay:
                IsGameComplete = false;
                ActiveScreenObj = gamePlayScreen;
                break;
        }

        ActiveScreenObj.SetActive(true);
    }

    public void ShowPopUp(PopUp popup)
    {
        if (ActivePopup == popup) return;
        HidePopUp();
        ActivePopup = popup;

        switch (popup)
        {
            case PopUp.GameOver:
                ActivePopUpObj = gameOverPopup;
                break;
            case PopUp.LevelComplete:
                ActivePopUpObj = levelCompPopup;
                break;
            case PopUp.PlayerFind:
                ActivePopUpObj = playerFindPopup;
                break;
            case PopUp.None:
            default: return;
        }

        ActivePopUpObj.SetActive(true);
    }

    public static void HidePopUp()
    {
        ActivePopup = PopUp.None;
        if (ActivePopUpObj) ActivePopUpObj.SetActive(false);
        ActivePopUpObj = null;
    }

    internal IEnumerator LeaveRoomAndLoadHome()
    {
        try
        {
            PhotonNetwork.LeaveRoom();
        }
        catch (Exception)
        {
            // ignored
        }

        while (PhotonNetwork.InRoom) yield return null;

        try
        {
            PhotonNetwork.Disconnect();
        }
        catch (Exception)
        {
            // ignored
        }

        while (PhotonNetwork.IsConnected) yield return null;
        try
        {
            PhotonNetwork.DestroyAll();
        }
        catch (Exception)
        {
            // ignored
        }

        HidePopUp();
        ShowScreen(Screens.Home);
    }
}