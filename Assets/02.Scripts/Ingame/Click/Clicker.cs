using UnityEngine;
using UnityEngine.InputSystem;

// 클릭을 하면 카피바라를 때리는 클리커
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 클릭 처리
        HandleClick();
    }

    private void HandleClick()
    {
        // 이번 프레임에 누름을 뗐는지 확인
        Pointer pointer = Pointer.current;

        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 스크린 좌표계 --> 월드 좌표계
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 위치에 있는 콜라이더 찾기
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);

        if (hitCollider == null)
        {
            return;
        }

        // 카피바라 확인 및 때리기
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }
}