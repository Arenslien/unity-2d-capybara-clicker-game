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
        // 피버 배율을 곱해 최종 대미지를 만든다(피버가 아니면 1배)
        double finalDamage = damage * FeverManager.Instance.DamageMultiplier;
        Debug.Log($"카피바라 맞음! 대미지: {finalDamage}");

        // 대미지만큼 골드를 번다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, finalDamage));

        // 클릭 정보를 묶어 모든 피드백에 전달한다
        ClickInfo clickInfo = new ClickInfo(finalDamage, hitPosition, clickType);
        _feedbackContainer.PlayAllFeedback(clickInfo);

        // 수동 클릭이면 대미지를 준 뒤에 피버 게이지를 채운다(가득 채운 클릭은 1배)
        if (clickType == ClickType.Manual)
        {
            FeverManager.Instance.TryCharge();
        }
    }
}