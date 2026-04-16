using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LaunchScreen : MonoBehaviour
{
    [SerializeField] private Slider launchSlider;
    private Tween _launchTween;

    private void Start()
    {
        _launchTween = launchSlider.DOValue(100, 5f).SetEase(Ease.Linear).OnComplete(LoadHomeScreen);
    }

    private void LoadHomeScreen()
    {
        _launchTween?.Kill();
        GameManager.Inst.ShowScreen(GeneralDataManager.Screens.Home);
    }
}