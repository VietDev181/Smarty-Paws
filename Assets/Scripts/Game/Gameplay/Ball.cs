using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class Ball : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI expressionText;

    public int Result { get; private set; }
    public string Expression { get; private set; }

    public event Action<Ball> OnClicked;

    private bool isInteractable;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private Vector3 baseScale;

    private void Awake()
    {
        if (expressionText == null)
        {
            expressionText = GetComponentInChildren<TextMeshProUGUI>(true);
        }
        if (expressionText != null)
        {
            expressionText.raycastTarget = false;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            baseColor = spriteRenderer.color;
        }

        var canvas = GetComponentInChildren<Canvas>(true);
        if (spriteRenderer != null && canvas != null)
        {
            canvas.overrideSorting = true;
            canvas.sortingLayerID = spriteRenderer.sortingLayerID;
            canvas.sortingOrder = spriteRenderer.sortingOrder + 1;
        }
    }

    public void Setup(string expression, int result)
    {
        Expression = expression;
        Result = result;
        if (expressionText != null)
        {
            expressionText.text = expression;
        }
        baseScale = transform.localScale;
        isInteractable = true;
        PlayAppearAnimation();
    }

    public void Disable()
    {
        isInteractable = false;
    }

    private void OnMouseDown()
    {
        if (!isInteractable) return;
        OnClicked?.Invoke(this);
    }

    private void PlayAppearAnimation()
    {
        transform.localScale = Vector3.zero;
        transform.DOScale(baseScale, 0.25f)
            .SetEase(Ease.OutBack)
            .SetLink(gameObject);
    }

    public void PlayCorrectAnimation(Action onComplete)
    {
        Disable();
        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(transform.DOPunchScale(baseScale * 0.5f, 0.2f, 1, 0.5f));
        if (spriteRenderer != null)
        {
            seq.Join(spriteRenderer.DOColor(Color.green, 0.1f).SetLoops(2, LoopType.Yoyo));
        }
        seq.Append(transform.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        seq.OnComplete(() => onComplete?.Invoke());
    }

    public void PlayFadeOutAnimation(Action onComplete)
    {
        Disable();
        transform.DOScale(0f, 0.25f)
            .SetEase(Ease.InBack)
            .SetLink(gameObject)
            .OnComplete(() => onComplete?.Invoke());
    }

    public void PlayWrongAnimation()
    {
        Disable();
        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(transform.DOShakePosition(0.4f, 0.3f, 20, 90, false, true));
        if (spriteRenderer != null)
        {
            seq.Join(spriteRenderer.DOColor(Color.red, 0.1f).SetLoops(2, LoopType.Yoyo));
            seq.AppendCallback(() =>
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = new Color(baseColor.r * 0.5f, baseColor.g * 0.5f, baseColor.b * 0.5f, 0.7f);
                }
            });
        }
    }
}
