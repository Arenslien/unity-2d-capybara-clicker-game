using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        Debug.Log($"카피바라 맞음! 대미지: {damage}");

        // 대미지만큼 골드를 번다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, damage));

        // 클릭 정보를 묶어 모든 피드백에 전달한다
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);
        _feedbackContainer.PlayAllFeedback(clickInfo);
    }
}