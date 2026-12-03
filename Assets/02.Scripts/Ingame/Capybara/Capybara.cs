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

    public void Hit(double damage)
    {
        Debug.Log($"카피바라 맞음! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);

        _feedbackContainer.PlayAllFeedback();
    }
}