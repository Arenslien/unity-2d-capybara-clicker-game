using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private ScaleFeedback _scaleFeedback;
    private FlashFeedback _flashFeedback;

    private void Awake()
    {
        _scaleFeedback = GetComponentInChildren<ScaleFeedback>();
        _flashFeedback = GetComponentInChildren<FlashFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라 맞음! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);

        _scaleFeedback.PlayScale();
        _flashFeedback.PlayFlash();
    }
}