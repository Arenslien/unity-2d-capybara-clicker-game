using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    // 카피바라를 때리는 방법
    // 1. 사용자: 마우스 클릭
    // 2. 오리:    자동 클릭
    // 3. 스페이스바:   클릭
    // - 위 규칙은 상호작용에 의해서 이루어진다.

    public void Click()
    {
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라 맞음! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);
    }
}