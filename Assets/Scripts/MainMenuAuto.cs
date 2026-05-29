using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class MainMenuAuto : MonoBehaviour
{
    [Header("Scene Settings")]
    public string playSceneName = "Level1";

    [Header("Title Settings")]
    public string gameTitle = "TURBO CIRCUIT CHALLENGE";

    [Header("Button Text")]
    public string playButtonText = "PLAY";
    public string quitButtonText = "QUIT";

    private Canvas canvas;

    void Start()
    {
        CreateEventSystem();
        CreateCanvas();
        CreateBackground();
        CreateTitle();
        CreatePlayButton();
        CreateQuitButton();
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
        GameObject canvasObject = new GameObject("Canvas");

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
        GameObject backgroundObject = new GameObject("Background");
        backgroundObject.transform.SetParent(canvas.transform, false);

        Image backgroundImage = backgroundObject.AddComponent<Image>();
        backgroundImage.color = new Color(0.05f, 0.05f, 0.08f, 1f);

        RectTransform rectTransform = backgroundObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    void CreateTitle()
    {
        GameObject titleObject = new GameObject("TitleText");
        titleObject.transform.SetParent(canvas.transform, false);

        TMP_Text titleText = titleObject.AddComponent<TextMeshProUGUI>();
        titleText.text = gameTitle;
        titleText.fontSize = 58;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = Color.white;
        titleText.fontStyle = FontStyles.Bold;

        RectTransform rectTransform = titleObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(0, 220);
        rectTransform.sizeDelta = new Vector2(1200, 130);
    }

    void CreatePlayButton()
    {
        Button playButton = CreateButton(
            "PlayButton",
            playButtonText,
            new Vector2(0, 40)
        );

        playButton.onClick.AddListener(PlayGame);
    }

    void CreateQuitButton()
    {
        Button quitButton = CreateButton(
            "QuitButton",
            quitButtonText,
            new Vector2(0, -90)
        );

        quitButton.onClick.AddListener(QuitGame);
    }

    Button CreateButton(string objectName, string buttonText, Vector2 position)
    {
        GameObject buttonObject = new GameObject(objectName);
        buttonObject.transform.SetParent(canvas.transform, false);

        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(1f, 1f, 1f, 0.9f);

        Button button = buttonObject.AddComponent<Button>();

        ColorBlock colorBlock = button.colors;
        colorBlock.normalColor = Color.white;
        colorBlock.highlightedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colorBlock.pressedColor = new Color(0.65f, 0.65f, 0.65f, 1f);
        button.colors = colorBlock;

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = new Vector2(320, 85);

        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(buttonObject.transform, false);

        TMP_Text tmpText = textObject.AddComponent<TextMeshProUGUI>();
        tmpText.text = buttonText;
        tmpText.fontSize = 38;
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.color = Color.black;
        tmpText.fontStyle = FontStyles.Bold;

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return button;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(playSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Keluar dari game");
        Application.Quit();
    }
}