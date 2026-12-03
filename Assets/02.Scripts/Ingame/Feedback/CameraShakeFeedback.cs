using DG.Tweening;
using UnityEngine;

// 카피바라를 직접 클릭했을 때 메인 카메라를 흔드는 피드백
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라 흔들기")]
    [SerializeField] private float _duration = 0.15f;
    [SerializeField] private float _strength = 0.1f;
    [SerializeField] private int _vibrato = 20;
    [SerializeField] private float _randomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 찾고, 없으면 알린다
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        // 카메라와 흔들기 전 기준 위치를 저장한다
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 수동 클릭일 때만 흔든다
        if (clickInfo.ClickType != ClickType.Manual) return;

        // 이전 흔들기를 끊고 기준 위치로 되돌린다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 화면 평면(X, Y)으로만 흔든다
        Vector3 strength = new Vector3(_strength, _strength, 0f);
        _cameraTransform.DOShakePosition(_duration, strength, _vibrato, _randomness);
    }
}