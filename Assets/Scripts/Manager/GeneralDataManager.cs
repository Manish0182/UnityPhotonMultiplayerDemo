using UnityEngine;

public class GeneralDataManager : SingletonComponent<GeneralDataManager>
{
    public enum Screens
    {
        Launch,
        Home,
        GamePlay
    }

    public static Screens ActiveScreen = Screens.GamePlay;
    public static GameObject ActiveScreenObj;

    public enum PopUp
    {
        None,
        GameOver,
        LevelComplete,
        PlayerFind
    }

    public static PopUp ActivePopup = PopUp.None;
    public static GameObject ActivePopUpObj;
}