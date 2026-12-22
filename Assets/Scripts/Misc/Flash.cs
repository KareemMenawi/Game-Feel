using System.Collections;
using UnityEngine;

public class Flash : MonoBehaviour
{
    private SpriteRenderer[] _fillSprite;
    [SerializeField] private float _flashDuration = 0.2f;

    private Coroutine _flashRoutine;

    [SerializeField] private Material _defaultMaterial;
    [SerializeField] private Material _flashMaterial;
    private void Awake()
    {
        _fillSprite = GetComponentsInChildren<SpriteRenderer>();
    }

    public void FlashObject()
    {
        if (_fillSprite == null || !isActiveAndEnabled) return;

        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        foreach (SpriteRenderer sr in _fillSprite)
        {
            sr.material = _flashMaterial;
        }
        yield return new WaitForSeconds(_flashDuration);
        foreach (SpriteRenderer sr in _fillSprite)
        {
            sr.material = _defaultMaterial;
        }
        _flashRoutine = null;
    }
}