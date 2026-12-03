using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라 맞음! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);

        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.PlayFeedback();
        }
    }
}