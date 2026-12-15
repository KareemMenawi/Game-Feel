using System.Collections;
using UnityEngine;

public class Flash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _fillSprite;
    [SerializeField] private float _flashDuration = 0.2f;

    private Color _originalColor;
    private Coroutine _flashRoutine;

    private void Awake()
    {
        if (_fillSprite != null)
            _originalColor = _fillSprite.color;

    }

    private void OnDisable()
    {
        _flashRoutine = null;
        if (_fillSprite != null)
            _fillSprite.color = _originalColor;
    }

    public void FlashObject(Color color)
    {
        if (_fillSprite == null || !isActiveAndEnabled) return;

        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(FlashRoutine(color));
    }

    private IEnumerator FlashRoutine(Color color)
    {
        _fillSprite.color = color;
        yield return new WaitForSeconds(_flashDuration);
        _fillSprite.color = _originalColor;
        _flashRoutine = null;
    }
}