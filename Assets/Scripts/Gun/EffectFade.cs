using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EffectFade : MonoBehaviour
{
    [SerializeField] private float _fadeDuration = 3f;

    private SpriteRenderer _spriteRenderer;
    private float _initialAlpha;
    private float _elapsedTime;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _initialAlpha = _spriteRenderer.color.a;
    }

    private void OnEnable()
    {
        _elapsedTime = 0f;
        SetAlpha(_initialAlpha);
    }

    private void Update()
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _fadeDuration)
        {
            SetAlpha(0f);
            GameManager.Instance.PoolManager.Release(gameObject);
            return;
        }

        float t = _elapsedTime / _fadeDuration;
        SetAlpha(Mathf.Lerp(_initialAlpha, 0f, t));
    }

    private void SetAlpha(float alpha)
    {
        Color color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color;
    }
}