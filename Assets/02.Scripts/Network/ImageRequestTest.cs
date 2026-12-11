using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "";
    [SerializeField] private RawImage _rawImage;

    private float _initialSize;

    private void Start()
    {
        _initialSize = _rawImage.rectTransform.rect.width;
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(_url);

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"에러: {www.result} / {www.error}");
            yield break;
        }

        _rawImage.texture = ((DownloadHandlerTexture)www.downloadHandler).texture;
        // _rawImage.texture = DownloadHandlerTexture.GetContent(www);
        _rawImage.SetNativeSize();
        RectTransform rectTransform = _rawImage.GetComponent<RectTransform>();

        float originalWidth = _rawImage.texture.width;
        float originalHeight = _rawImage.texture.height;
        int maxValue = (int)Mathf.Max(originalWidth, originalHeight);

        float scaleValue = _initialSize / maxValue;

        float resizedWidth = originalWidth * scaleValue;
        float resizedHeight = originalHeight * scaleValue;

        rectTransform.sizeDelta = new Vector2(resizedWidth, resizedHeight);
    }
}