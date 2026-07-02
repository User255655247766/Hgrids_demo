using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class DamageTextManager : MonoBehaviour
{
    private static DamageTextManager instance;
    public static DamageTextManager Instance => instance;

    [Header("字体设置")]
    public TMP_FontAsset damageFont;

    [Header("文字设置")]
    public float showDuration = 1.5f;
    public float floatSpeed = 1.5f;
    public float floatHeight = 1.5f;
    public float damageTextSize = 18;
    public float criticalTextSize = 18;
    public float dodgeTextSize = 18;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowDamageText(Transform target, int damage, bool isCritical = false)
    {
        if (target == null) return;

        GameObject textObj = CreateDamageTextObject(target, damage.ToString(), isCritical ? criticalTextSize : damageTextSize, isCritical ? Color.red : Color.white, isCritical);
        StartCoroutine(AnimateDamageText(textObj));
    }

    public void ShowDodgeText(Transform target)
    {
        if (target == null) return;

        GameObject textObj = CreateDamageTextObject(target, "闪", dodgeTextSize, new Color(0.5f, 0.8f, 1f), false);
        StartCoroutine(AnimateDamageText(textObj));
    }

    public void ShowHealText(Transform target, int healAmount)
    {
        if (target == null) return;

        GameObject textObj = CreateDamageTextObject(target, $"+{healAmount}", damageTextSize, Color.green, false);
        StartCoroutine(AnimateDamageText(textObj));
    }

    private GameObject CreateDamageTextObject(Transform target, string text, float fontSize, Color color, bool isCritical)
    {
        Vector3 spawnPos = target.position + Vector3.up * 2f;

        GameObject canvasObj = new GameObject("DamageTextCanvas");
        canvasObj.transform.position = spawnPos;
        canvasObj.transform.SetParent(target.parent);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.scaleFactor = 1;

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(200, 50);

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject textObj = new GameObject("DamageText");
        textObj.transform.SetParent(canvasObj.transform, false);

        TextMeshProUGUI textComp = textObj.AddComponent<TextMeshProUGUI>();
        textComp.text = isCritical ? $"{text}!" : text;
        textComp.fontSize = fontSize;
        textComp.color = color;
        textComp.alignment = TextAlignmentOptions.Center;
        textComp.enableWordWrapping = false;
        
        if (damageFont != null)
        {
            textComp.font = damageFont;
        }

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.sizeDelta = Vector2.zero;

        CanvasGroup canvasGroup = canvasObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1;

        return canvasObj;
    }

    private IEnumerator AnimateDamageText(GameObject textObj)
    {
        Vector3 startPos = textObj.transform.position;
        Vector3 endPos = startPos + Vector3.up * floatHeight;
        float elapsed = 0f;

        CanvasGroup canvasGroup = textObj.GetComponent<CanvasGroup>();

        while (elapsed < showDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / showDuration;

            textObj.transform.position = Vector3.Lerp(startPos, endPos, t);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f - t;
            }

            yield return null;
        }

        Destroy(textObj);
    }
}