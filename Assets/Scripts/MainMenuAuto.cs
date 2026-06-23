using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class MainMenuAuto : MonoBehaviour
{
    [Header("Scene Settings")]
    public string playSceneName = "Level1";

    [Header("Racing Theme Settings")]
    public string gameTitle = "<color=#FFD300>TURBO</color> CIRCUIT\n<size=55%>CHALLENGE EXTREME</size>";

    [Header("Theme Colors")]
    public Color asphaltDark = new Color(0.05f, 0.05f, 0.07f, 1f);       // Hitam Carbon/Aspal (Kembali Aktif!)
    public Color neonYellow = new Color(1f, 0.83f, 0f, 1f);            // Kuning Racing Menyala
    public Color normalButtonColor = new Color(0.12f, 0.12f, 0.15f, 0.85f); // Abu-abu gelap premium
    public Color textWhite = new Color(0.95f, 0.95f, 0.95f, 1f);

    private Canvas canvas;
    private GameObject mainMenuPanel;
    private GameObject settingsPanel;

    // Untuk keperluan animasi slide-in
    private RectTransform titleRect;
    private RectTransform[] buttonRects = new RectTransform[3];
    private Vector2[] targetBtnPositions = new Vector2[3];

    void Start()
    {
        CreateEventSystem();
        CreateCanvas();
        CreateBackground(); // Membuat background gelap kembali aktif di awal game

        CreateMainMenuPanel();
        CreateSettingsPanel();

        // Setup awal halaman menu
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);

        // Jalankan animasi tombol meluncur dari luar layar kiri secara halus
        StartCoroutine(AnimateMenuEntrance());
    }

    void CreateEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }
    }

    void CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas_MainMenu");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920, 1080);
        canvasScaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
    }

    void CreateBackground()
    {
        GameObject bgObj = new GameObject("AsphaltBackground");
        bgObj.transform.SetParent(canvas.transform, false);

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = asphaltDark;

        RectTransform rect = bgObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    // --- PANEL UTAMA (MAIN MENU) ---
    void CreateMainMenuPanel()
    {
        mainMenuPanel = new GameObject("MainMenuPanel");
        mainMenuPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = mainMenuPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Judul Game (Rata Kiri, Bold Italic, Sedikit Miring)
        GameObject titleObj = new GameObject("GameTitle");
        titleObj.transform.SetParent(mainMenuPanel.transform, false);

        TMP_Text titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = gameTitle;
        titleText.fontSize = 95;
        titleText.alignment = TextAlignmentOptions.Left;
        titleText.fontStyle = FontStyles.Bold | FontStyles.Italic;

        titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.5f);
        titleRect.anchorMax = new Vector2(0f, 0.5f);
        titleRect.pivot = new Vector2(0f, 0.5f);
        titleRect.anchoredPosition = new Vector2(-1200, 260); // Koordinat awal di luar layar untuk animasi meluncur
        titleRect.sizeDelta = new Vector2(1100, 300);
        titleRect.localEulerAngles = new Vector3(0, 0, -1.5f); // Efek miring sporty

        // Formasi Tombol Berundak khas game racing profesional
        buttonRects[0] = CreateRacingButton("PlayBtn", "START ENGINE", new Vector2(120, 10), mainMenuPanel.transform, PlayGame);
        buttonRects[1] = CreateRacingButton("SettingsBtn", "GARAGE OPTIONS", new Vector2(155, -85), mainMenuPanel.transform, OpenSettings);
        buttonRects[2] = CreateRacingButton("QuitBtn", "QUIT RACE", new Vector2(190, -180), mainMenuPanel.transform, QuitGame);

        // Catat posisi asli tombol, lalu sembunyikan ke kiri untuk dianimasikan nanti
        for (int i = 0; i < 3; i++)
        {
            targetBtnPositions[i] = buttonRects[i].anchoredPosition;
            buttonRects[i].anchoredPosition = new Vector2(-1200, targetBtnPositions[i].y);
        }
    }

    // --- PANEL PENGATURAN (SETTINGS) ---
    void CreateSettingsPanel()
    {
        settingsPanel = new GameObject("SettingsPanel");
        settingsPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = settingsPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Judul Menu Settings
        GameObject titleObj = new GameObject("SettingsTitle");
        titleObj.transform.SetParent(settingsPanel.transform, false);

        TMP_Text titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "RACE OPTIONS";
        titleText.fontSize = 75;
        titleText.color = neonYellow;
        titleText.fontStyle = FontStyles.Bold | FontStyles.Italic;

        RectTransform sTitleRect = titleObj.GetComponent<RectTransform>();
        sTitleRect.anchorMin = new Vector2(0f, 0.5f);
        sTitleRect.anchorMax = new Vector2(0f, 0.5f);
        sTitleRect.pivot = new Vector2(0f, 0.5f);
        sTitleRect.anchoredPosition = new Vector2(120, 260);
        sTitleRect.sizeDelta = new Vector2(800, 150);
        sTitleRect.localEulerAngles = new Vector3(0, 0, -1.5f);

        // Informasi Kontrol Game
        GameObject infoObj = new GameObject("ControlsInfo");
        infoObj.transform.SetParent(settingsPanel.transform, false);
        TMP_Text infoText = infoObj.AddComponent<TextMeshProUGUI>();
        infoText.text = "<color=#FFD300>CONTROLS:</color>\n- STEER: A/D or LEFT/RIGHT ARROW\n- GAS/BRAKE: W / S\n- HANDBRAKE: SPACEBAR";
        infoText.fontSize = 30;
        infoText.color = textWhite;
        infoText.fontStyle = FontStyles.Bold;
        infoText.lineSpacing = 15;

        RectTransform infoRect = infoObj.GetComponent<RectTransform>();
        infoRect.anchorMin = new Vector2(0f, 0.5f);
        infoRect.anchorMax = new Vector2(0f, 0.5f);
        infoRect.pivot = new Vector2(0f, 0.5f);
        infoRect.anchoredPosition = new Vector2(130, 30);
        infoRect.sizeDelta = new Vector2(800, 250);

        // Tombol Kembali ke Menu Utama
        CreateRacingButton("BackBtn", "RETURN TO MENU", new Vector2(120, -180), settingsPanel.transform, CloseSettings);
    }

    // --- FUNGSI PEMBUAT TOMBOL RACING AUTOMATIC ---
    RectTransform CreateRacingButton(string name, string text, Vector2 pos, Transform parent, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = normalButtonColor;

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(action);

        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(460, 78);
        rect.localEulerAngles = new Vector3(0, 0, -2f); // Tombol miring dinamis

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);

        TMP_Text tmpText = txtObj.AddComponent<TextMeshProUGUI>();
        tmpText.text = text;
        tmpText.fontSize = 28;
        tmpText.color = textWhite;
        tmpText.alignment = TextAlignmentOptions.Left;
        tmpText.margin = new Vector4(45, 0, 0, 0);
        tmpText.fontStyle = FontStyles.Bold | FontStyles.Italic;

        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        // Pasang class helper untuk efek interaktif hover mouse
        MainMenuDynamicHover hoverHelper = btnObj.AddComponent<MainMenuDynamicHover>();
        hoverHelper.Setup(tmpText, textWhite, neonYellow, btnImg, normalButtonColor);

        return rect;
    }

    // --- COROUTINE ANIMASI MASUK (SMOOTH SLIDE-IN) ---
    IEnumerator AnimateMenuEntrance()
    {
        float duration = 0.8f;
        float time = 0;

        Vector2 startTitlePos = new Vector2(-1200, 260);
        Vector2 targetTitlePos = new Vector2(120, 260);

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            t = t * t * (3f - 2f * t); // Formula Easing Smoothstep agar pergerakan tidak kaku

            // Geser judul game masuk ke layar
            titleRect.anchoredPosition = Vector2.Lerp(startTitlePos, targetTitlePos, t);

            // Geser tombol satu per satu dengan jeda waktu sedikit (Staggered Effect)
            for (int i = 0; i < 3; i++)
            {
                float delay = i * 0.12f;
                float buttonT = Mathf.Clamp01((time - delay) / (duration - 0.2f));
                buttonT = buttonT * buttonT * (3f - 2f * buttonT);

                Vector2 startBtnPos = new Vector2(-1200, targetBtnPositions[i].y);
                buttonRects[i].anchoredPosition = Vector2.Lerp(startBtnPos, targetBtnPositions[i], buttonT);
            }

            yield return null;
        }
    }

    // --- FUNGSI LOGIKA PERPINDAHAN PANEL ---
    public void PlayGame() { SceneManager.LoadScene(playSceneName); }
    public void OpenSettings() { mainMenuPanel.SetActive(false); settingsPanel.SetActive(true); }
    public void CloseSettings() { mainMenuPanel.SetActive(true); settingsPanel.SetActive(false); }
    public void QuitGame() { Application.Quit(); }
}

// =========================================================================
//  🏎️ CLASS HELPER INTERAKTIF (TERINTEGRASI DI DALAM SATU FILE)
// =========================================================================
public class MainMenuDynamicHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TMP_Text targetText;
    private Image buttonImage;
    private Color originalTextColor;
    private Color hoverTextColor;
    private Color originalBtnColor;
    private string baseText;
    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private bool initialized = false;

    public void Setup(TMP_Text text, Color normText, Color hoverText, Image bgImg, Color normBg)
    {
        targetText = text;
        baseText = text.text;
        originalTextColor = normText;
        hoverTextColor = hoverText;
        buttonImage = bgImg;
        originalBtnColor = normBg;
        rectTransform = GetComponent<RectTransform>();
        initialized = true;
    }

    // Saat mouse menyentuh tombol: Bergeser maju, muncul tanda panah, teks menyala kuning
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!initialized) return;
        originalPosition = rectTransform.anchoredPosition;

        rectTransform.anchoredPosition = originalPosition + new Vector2(35f, 0f); // Tombol maju 35px ke kanan
        targetText.text = "►  " + baseText;
        targetText.color = hoverTextColor;
        buttonImage.color = new Color(hoverTextColor.r, hoverTextColor.g, hoverTextColor.b, 0.2f); // Glow background halus
    }

    // Saat mouse keluar tombol: Kembali ke formasi barisan semula
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!initialized) return;
        rectTransform.anchoredPosition = originalPosition;
        targetText.text = baseText;
        targetText.color = originalTextColor;
        buttonImage.color = originalBtnColor;
    }
}