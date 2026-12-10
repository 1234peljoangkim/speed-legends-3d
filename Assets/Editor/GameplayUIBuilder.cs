using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class GameplayUIBuilder
{
    [MenuItem("Speed Legends/Create Gameplay HUD & Touch UI")]
    public static void CreateGameplayHUDAndTouchUI()
    {
        EnsureEventSystem();

        GameObject canvasGo = GameObject.Find("GameplayCanvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("GameplayCanvas");
            Undo.RegisterCreatedObjectUndo(canvasGo, "Create GameplayCanvas");
        }

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = Undo.AddComponent<Canvas>(canvasGo);
        }
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = Undo.AddComponent<CanvasScaler>(canvasGo);
        }
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        if (canvasGo.GetComponent<GraphicRaycaster>() == null)
        {
            Undo.AddComponent<GraphicRaycaster>(canvasGo);
        }

        for (int i = canvasGo.transform.childCount - 1; i >= 0; i--)
        {
            Undo.DestroyObjectImmediate(canvasGo.transform.GetChild(i).gameObject);
        }

        TMP_Text lapText = CreateTmpLabel(
            canvasGo.transform,
            "LapText",
            "LAP 1/3",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(220f, -65f),
            new Vector2(360f, 60f),
            36,
            TextAlignmentOptions.TopLeft
        );

        TMP_Text timerText = CreateTmpLabel(
            canvasGo.transform,
            "TimerText",
            "00:00.00",
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(220f, -125f),
            new Vector2(360f, 55f),
            32,
            TextAlignmentOptions.TopLeft
        );

        TMP_Text speedText = CreateTmpLabel(
            canvasGo.transform,
            "SpeedText",
            "0 KM/H",
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(-220f, -65f),
            new Vector2(360f, 65f),
            40,
            TextAlignmentOptions.TopRight
        );

        TMP_Text statusText = CreateTmpLabel(
            canvasGo.transform,
            "StatusText",
            "GET READY 3",
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(0f, -140f),
            new Vector2(700f, 75f),
            44,
            TextAlignmentOptions.Center
        );

        Button steerLeftBtn = CreateTouchButton(
            canvasGo.transform,
            "SteerLeftButton",
            "<",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(150f, 160f),
            new Vector2(170f, 150f),
            new Color(0.18f, 0.22f, 0.28f, 0.85f)
        );

        Button steerRightBtn = CreateTouchButton(
            canvasGo.transform,
            "SteerRightButton",
            ">",
            new Vector2(0f, 0f),
            new Vector2(0f, 0f),
            new Vector2(345f, 160f),
            new Vector2(170f, 150f),
            new Color(0.18f, 0.22f, 0.28f, 0.85f)
        );

        Button brakeBtn = CreateTouchButton(
            canvasGo.transform,
            "BrakeButton",
            "BRAKE",
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(-365f, 145f),
            new Vector2(150f, 120f),
            new Color(0.65f, 0.18f, 0.18f, 0.85f)
        );

        Button handbrakeBtn = CreateTouchButton(
            canvasGo.transform,
            "HandbrakeButton",
            "DRIFT",
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(-365f, 285f),
            new Vector2(150f, 105f),
            new Color(0.55f, 0.35f, 0.12f, 0.85f)
        );

        Button nitroBtn = CreateTouchButton(
            canvasGo.transform,
            "NitroButton",
            "NITRO",
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(-175f, 305f),
            new Vector2(180f, 110f),
            new Color(0.12f, 0.45f, 0.78f, 0.85f)
        );

        Button throttleBtn = CreateTouchButton(
            canvasGo.transform,
            "ThrottleButton",
            "GAS",
            new Vector2(1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(-175f, 155f),
            new Vector2(180f, 160f),
            new Color(0.16f, 0.58f, 0.25f, 0.85f)
        );

        GameObject playerCarGo = GameObject.Find("PlayerCar_Prototype");
        CarController playerCar = playerCarGo != null ? playerCarGo.GetComponent<CarController>() : null;
        RaceManager raceManager = Object.FindFirstObjectByType<RaceManager>();

        GameplayHUD hud = canvasGo.GetComponent<GameplayHUD>();
        if (hud == null)
        {
            hud = Undo.AddComponent<GameplayHUD>(canvasGo);
        }

        SerializedObject hudSo = new SerializedObject(hud);
        if (playerCar != null) hudSo.FindProperty("playerCar").objectReferenceValue = playerCar;
        if (raceManager != null) hudSo.FindProperty("raceManager").objectReferenceValue = raceManager;
        hudSo.FindProperty("speedText").objectReferenceValue = speedText;
        hudSo.FindProperty("lapText").objectReferenceValue = lapText;
        hudSo.FindProperty("timerText").objectReferenceValue = timerText;
        hudSo.FindProperty("statusText").objectReferenceValue = statusText;
        hudSo.ApplyModifiedProperties();
        EditorUtility.SetDirty(hud);

        MobileInputUI mobileInput = canvasGo.GetComponent<MobileInputUI>();
        if (mobileInput == null)
        {
            mobileInput = Undo.AddComponent<MobileInputUI>(canvasGo);
        }

        SerializedObject mobileSo = new SerializedObject(mobileInput);
        if (playerCar != null) mobileSo.FindProperty("targetCar").objectReferenceValue = playerCar;
        mobileSo.FindProperty("steerLeftButton").objectReferenceValue = steerLeftBtn;
        mobileSo.FindProperty("steerRightButton").objectReferenceValue = steerRightBtn;
        mobileSo.FindProperty("throttleButton").objectReferenceValue = throttleBtn;
        mobileSo.FindProperty("brakeButton").objectReferenceValue = brakeBtn;
        mobileSo.FindProperty("handbrakeButton").objectReferenceValue = handbrakeBtn;
        mobileSo.FindProperty("nitroButton").objectReferenceValue = nitroBtn;
        mobileSo.ApplyModifiedProperties();
        EditorUtility.SetDirty(mobileInput);

        Selection.activeGameObject = canvasGo;
        EditorUtility.DisplayDialog(
            "Speed Legends 3D",
            "Created GameplayCanvas with TextMeshPro HUD labels and touch control buttons wired to GameplayHUD and MobileInputUI.",
            "OK"
        );
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;

        GameObject eventSystemGo = new GameObject("EventSystem");
        Undo.RegisterCreatedObjectUndo(eventSystemGo, "Create EventSystem");
        eventSystemGo.AddComponent<EventSystem>();
        eventSystemGo.AddComponent<StandaloneInputModule>();
    }

    private static TMP_Text CreateTmpLabel(
        Transform parent,
        string name,
        string initialText,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPos,
        Vector2 size,
        int fontSize,
        TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = initialText;
        tmp.fontSize = fontSize;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateTouchButton(
        Transform parent,
        string name,
        string label,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPos,
        Vector2 size,
        Color bgColor)
    {
        GameObject btnGo = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(btnGo, $"Create {name}");
        btnGo.transform.SetParent(parent, false);

        RectTransform rect = btnGo.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        Image image = btnGo.AddComponent<Image>();
        image.color = bgColor;

        Button button = btnGo.AddComponent<Button>();
        button.targetGraphic = image;

        GameObject textGo = new GameObject("Label");
        textGo.transform.SetParent(btnGo.transform, false);

        RectTransform textRect = textGo.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 28;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        return button;
    }
}
