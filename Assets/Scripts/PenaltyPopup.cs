using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class PenaltyPopup : MonoBehaviour
{
    public static PenaltyPopup Instance;

    private Canvas canvas;
    private TextMeshProUGUI popup;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Canvas
        GameObject canvasObj = new GameObject("PenaltyCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Text
        GameObject textObj = new GameObject("PenaltyText");
        textObj.transform.SetParent(canvasObj.transform, false);

        popup = textObj.AddComponent<TextMeshProUGUI>();

        popup.text = "";
        popup.fontSize = 42;
        popup.alignment = TextAlignmentOptions.Center;
        popup.color = Color.red;
        popup.fontStyle = FontStyles.Bold;

        RectTransform rt = popup.rectTransform;

        rt.anchorMin = new Vector2(0.5f, 0.8f);
        rt.anchorMax = new Vector2(0.5f, 0.8f);
        rt.pivot = new Vector2(0.5f, 0.5f);

        rt.sizeDelta = new Vector2(800, 150);
        rt.anchoredPosition = Vector2.zero;
    }

    public void ShowPenalty()
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        popup.gameObject.SetActive(true);

        popup.text =
            "<color=#FF3333><size=52>⚠ MENABRAK RINTANGAN</size></color>\n" +
            "<color=#FFD700><size=42>-3 DETIK</size></color>";

        popup.alpha = 1;
        popup.transform.localScale = Vector3.one * 0.5f;

        float t = 0;

        while (t < 0.25f)
        {
            t += Time.deltaTime;

            popup.transform.localScale =
                Vector3.Lerp(Vector3.one * 0.5f,
                             Vector3.one,
                             t / 0.25f);

            yield return null;
        }

        yield return new WaitForSeconds(1.2f);

        t = 0;

        while (t < 0.4f)
        {
            t += Time.deltaTime;

            popup.alpha = Mathf.Lerp(1, 0, t / 0.4f);

            yield return null;
        }

        popup.text = "";
    }
}