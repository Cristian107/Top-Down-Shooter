using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    [SerializeField] private Image _crosshairImage;
    [SerializeField] private bool _followMouse = true;
    [SerializeField] private bool _hideSystemCursor = true;
    [SerializeField] private Vector2 _defaultSize = new Vector2(48f, 48f);
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _reloadColor = new Color(0.25f, 0.85f, 1f, 1f);
    [SerializeField, Min(1f)] private float _reloadPulseScale = 1.25f;
    [SerializeField, Min(0f)] private float _reloadSpinSpeed = 180f;

    private bool _isReloading;
    private float _reloadProgress;
    private Vector2 _baseSize;

    public static CrosshairController CreateRuntimeCrosshair()
    {
        GameObject canvasObject = new GameObject("RuntimeCrosshairCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject crosshairObject = new GameObject("RuntimeCrosshair");
        crosshairObject.transform.SetParent(canvasObject.transform, false);

        Image image = crosshairObject.AddComponent<Image>();
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(48f, 48f);

        return crosshairObject.AddComponent<CrosshairController>();
    }

    private void Awake()
    {
        if (_crosshairImage == null)
            _crosshairImage = GetComponent<Image>();

        if (_hideSystemCursor)
            Cursor.visible = false;

        SetSize(_defaultSize);
        SetReloading(false);
    }

    private void Update()
    {
        if (_followMouse && _crosshairImage != null)
            _crosshairImage.rectTransform.position = Input.mousePosition;

        UpdateReloadVisual();
    }

    public void SetCrosshairSprite(Sprite crosshairSprite)
    {
        if (_crosshairImage == null)
            return;

        _crosshairImage.enabled = crosshairSprite != null;
        _crosshairImage.sprite = crosshairSprite;
    }

    public void SetVisible(bool visible)
    {
        if (_crosshairImage != null)
            _crosshairImage.enabled = visible;

        if (_hideSystemCursor)
            Cursor.visible = !visible;
    }

    public void SetSize(Vector2 size)
    {
        _baseSize = size;

        if (_crosshairImage != null)
            _crosshairImage.rectTransform.sizeDelta = size;
    }

    public void SetReloading(bool isReloading)
    {
        _isReloading = isReloading;
        _reloadProgress = isReloading ? _reloadProgress : 0f;

        if (_crosshairImage == null)
            return;

        _crosshairImage.color = isReloading ? _reloadColor : _normalColor;

        if (!isReloading)
        {
            _crosshairImage.rectTransform.localRotation = Quaternion.identity;
            _crosshairImage.rectTransform.sizeDelta = _baseSize == Vector2.zero ? _defaultSize : _baseSize;
        }
    }

    public void SetReloadProgress(float progress)
    {
        _reloadProgress = Mathf.Clamp01(progress);
    }

    private void UpdateReloadVisual()
    {
        if (!_isReloading || _crosshairImage == null)
            return;

        RectTransform rect = _crosshairImage.rectTransform;
        rect.Rotate(0f, 0f, -_reloadSpinSpeed * Time.unscaledDeltaTime);

        Vector2 size = _baseSize == Vector2.zero ? _defaultSize : _baseSize;
        float pulse = Mathf.Lerp(1f, _reloadPulseScale, Mathf.PingPong(Time.unscaledTime * 2.5f, 1f));
        float progressScale = Mathf.Lerp(0.8f, 1.1f, _reloadProgress);
        rect.sizeDelta = size * pulse * progressScale;
    }
}
