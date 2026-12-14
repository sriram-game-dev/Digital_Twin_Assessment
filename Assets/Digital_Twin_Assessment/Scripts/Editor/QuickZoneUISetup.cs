using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class QuickZoneUISetup
{
    [MenuItem("Tools/Digital Twin/Create Zone UI Panel")]
    public static void CreateZoneUIPanel()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("No Canvas Found", "Please make sure a Canvas is in the active scene.", "OK");
            return;
        }

        Sprite uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // Remove previous generated UI if re-running
        GameObject oldPanel = GameObject.Find("Zone_UI_Panel");
        if (oldPanel != null) Undo.DestroyObjectImmediate(oldPanel);
        GameObject oldBar = GameObject.Find("Zone_Buttons_Bar");
        if (oldBar != null) Undo.DestroyObjectImmediate(oldBar);

        // Root Panel (Full-height Right-side drawer matching Factory_Overview)
        GameObject panel = CreateUIObject("Zone_UI_Panel", canvas.transform);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 0f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(400f, 0f);

        Image panelBg = panel.AddComponent<Image>();
        panelBg.color = new Color(0.145f, 0.165f, 0.20f, 1f);

        // Top_Card Header (matching Factory_Overview Top_Card)
        GameObject topCard = CreateUIObject("Top_Card", panel.transform);
        RectTransform topRect = topCard.GetComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0f, 1f);
        topRect.anchorMax = new Vector2(1f, 1f);
        topRect.pivot = new Vector2(0.5f, 1f);
        topRect.anchoredPosition = Vector2.zero;
        topRect.sizeDelta = new Vector2(0f, 75f);
        Image topBg = topCard.AddComponent<Image>();
        topBg.color = new Color(0.24f, 0.27f, 0.32f, 1f);

        // Green Status Dot
        GameObject dot = CreateUIObject("Status_Light", topCard.transform);
        RectTransform dotRect = dot.GetComponent<RectTransform>();
        dotRect.anchorMin = new Vector2(0f, 0.5f);
        dotRect.anchorMax = new Vector2(0f, 0.5f);
        dotRect.pivot = new Vector2(0.5f, 0.5f);
        dotRect.anchoredPosition = new Vector2(28f, 0f);
        dotRect.sizeDelta = new Vector2(12f, 12f);
        Image dotImg = dot.AddComponent<Image>();
        dotImg.sprite = uiSprite;
        dotImg.color = new Color(0.15f, 0.85f, 0.25f, 1f);

        // Title
        TMP_Text titleText = CreateText("Zone_Title", topCard.transform, "Assembly Zone", 22, FontStyles.Bold);
        RectTransform titleRect = titleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.5f);
        titleRect.anchorMax = new Vector2(1f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(10f, 0f);
        titleRect.sizeDelta = new Vector2(-110f, 40f);

        // Close Button
        Button closeBtn = CreateButton("Close_Zone_Button", topCard.transform, "X", new Vector2(36f, 36f));
        closeBtn.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
        RectTransform closeRect = closeBtn.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1f, 0.5f);
        closeRect.anchorMax = new Vector2(1f, 0.5f);
        closeRect.pivot = new Vector2(1f, 0.5f);
        closeRect.anchoredPosition = new Vector2(-16f, 0f);

        // Card 1: Occupancy Card
        GameObject occCard = CreateCard("Occupancy_Card", panel.transform, -95f, 120f, uiSprite);
        TMP_Text occLabel = CreateText("Occupancy_Label", occCard.transform, "Zone Occupancy", 14, FontStyles.Normal, new Color(0.75f, 0.78f, 0.82f));
        SetTopRect(occLabel.GetComponent<RectTransform>(), -15f, 22f);

        TMP_Text occValue = CreateText("Occupancy_Value", occCard.transform, "45 / 80", 18, FontStyles.Bold);
        SetTopRect(occValue.GetComponent<RectTransform>(), -40f, 26f);

        Slider slider = CreateSlider("Occupancy_Slider", occCard.transform);
        RectTransform sliderRect = slider.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0f, 1f);
        sliderRect.anchorMax = new Vector2(1f, 1f);
        sliderRect.pivot = new Vector2(0.5f, 1f);
        sliderRect.anchoredPosition = new Vector2(0f, -78f);
        sliderRect.sizeDelta = new Vector2(-40f, 18f);

        // Card 2: Peak Hours Card
        GameObject peakCard = CreateCard("PeakHours_Card", panel.transform, -230f, 90f, uiSprite);
        TMP_Text peakLabel = CreateText("PeakHours_Label", peakCard.transform, "Peak Hours", 14, FontStyles.Normal, new Color(0.75f, 0.78f, 0.82f));
        SetTopRect(peakLabel.GetComponent<RectTransform>(), -15f, 22f);

        TMP_Text peakValue = CreateText("PeakHours_Value", peakCard.transform, "10:00 AM - 2:00 PM", 18, FontStyles.Bold);
        SetTopRect(peakValue.GetComponent<RectTransform>(), -42f, 28f);

        // Card 3: Footfall / Occupancy Graph Card
        GameObject graphCard = CreateCard("Graph_Card", panel.transform, -335f, 210f, uiSprite);
        TMP_Text graphLabel = CreateText("Graph_Label", graphCard.transform, "Footfall / Occupancy Trend", 14, FontStyles.Normal, new Color(0.75f, 0.78f, 0.82f));
        SetTopRect(graphLabel.GetComponent<RectTransform>(), -15f, 22f);

        GameObject graphContainer = CreateUIObject("Graph_Container", graphCard.transform);
        RectTransform graphRect = graphContainer.GetComponent<RectTransform>();
        graphRect.anchorMin = new Vector2(0f, 0f);
        graphRect.anchorMax = new Vector2(1f, 0f);
        graphRect.pivot = new Vector2(0.5f, 0f);
        graphRect.anchoredPosition = new Vector2(0f, 18f);
        graphRect.sizeDelta = new Vector2(-40f, 140f);

        HorizontalLayoutGroup hlg = graphContainer.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 12f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        Image[] bars = new Image[6];
        for (int i = 0; i < bars.Length; i++)
        {
            GameObject barObj = CreateUIObject("Bar_" + (i + 1), graphContainer.transform);
            Image barImg = barObj.AddComponent<Image>();
            barImg.sprite = uiSprite;
            barImg.color = new Color(0.24f, 0.62f, 0.98f, 1f);
            barImg.type = Image.Type.Filled;
            barImg.fillMethod = Image.FillMethod.Vertical;
            barImg.fillOrigin = (int)Image.OriginVertical.Bottom;
            barImg.fillAmount = 0.5f;
            bars[i] = barImg;
        }

        // Bottom Action Buttons (Home & Interior View)
        GameObject bottomBtns = CreateUIObject("Zone_Bottom_Buttons", panel.transform);
        RectTransform bottomRect = bottomBtns.GetComponent<RectTransform>();
        bottomRect.anchorMin = new Vector2(0f, 0f);
        bottomRect.anchorMax = new Vector2(1f, 0f);
        bottomRect.pivot = new Vector2(0.5f, 0f);
        bottomRect.anchoredPosition = new Vector2(0f, 20f);
        bottomRect.sizeDelta = new Vector2(-32f, 44f);

        HorizontalLayoutGroup bottomLayout = bottomBtns.AddComponent<HorizontalLayoutGroup>();
        bottomLayout.spacing = 12f;
        bottomLayout.childControlWidth = true;
        bottomLayout.childControlHeight = true;
        bottomLayout.childForceExpandWidth = true;
        bottomLayout.childForceExpandHeight = true;

        CreateButton("Zone_Home_Button", bottomBtns.transform, "Home", new Vector2(160f, 44f));
        CreateButton("Zone_Interior_Button", bottomBtns.transform, "Interior View", new Vector2(160f, 44f));

        // Create Zone_Buttons_Bar (Bottom-Left) + 4 Zone Camera Points
        GameObject zoneBar = CreateUIObject("Zone_Buttons_Bar", canvas.transform);
        RectTransform barRect = zoneBar.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(0f, 0f);
        barRect.anchorMax = new Vector2(0f, 0f);
        barRect.pivot = new Vector2(0f, 0f);
        barRect.anchoredPosition = new Vector2(20f, 20f);
        barRect.sizeDelta = new Vector2(560f, 44f);

        HorizontalLayoutGroup barLayout = zoneBar.AddComponent<HorizontalLayoutGroup>();
        barLayout.spacing = 10f;
        barLayout.childControlWidth = true;
        barLayout.childControlHeight = true;
        barLayout.childForceExpandWidth = true;
        barLayout.childForceExpandHeight = true;

        GameObject zonePointsRoot = GameObject.Find("Zone_Points");
        if (zonePointsRoot == null)
        {
            zonePointsRoot = new GameObject("Zone_Points");
            Undo.RegisterCreatedObjectUndo(zonePointsRoot, "Create Zone_Points");
        }

        string[] zoneNames = { "Warehouse Zone", "Production Zone", "Packing Zone", "Dispatch Zone" };
        string[] cctvMatchNames = { "CCTV_01_Warehouse", "CCTV_02_Production", "CCTV_03_Packing", "CCTV_04_Dispatch" };
        Vector3[] fallbackPositions =
        {
            new Vector3(-18f, 12f, 12f),
            new Vector3(0f, 14f, 10f),
            new Vector3(-16f, 12f, -14f),
            new Vector3(16f, 12f, -14f)
        };
        int[] occupancies = { 34, 62, 28, 19 };
        int[] capacities = { 50, 80, 40, 30 };
        string[] peakHoursList = { "9:00 AM - 12:00 PM", "10:00 AM - 2:00 PM", "1:00 PM - 5:00 PM", "3:00 PM - 6:00 PM" };

        ZoneData[] createdZones = new ZoneData[zoneNames.Length];
        for (int i = 0; i < zoneNames.Length; i++)
        {
            Button zBtn = CreateButton("Btn_" + zoneNames[i].Replace(" ", "_"), zoneBar.transform, zoneNames[i], new Vector2(130f, 40f));

            GameObject pointObj = new GameObject("ZonePoint_" + (i + 1) + "_" + zoneNames[i].Replace(" ", "_"));
            pointObj.transform.SetParent(zonePointsRoot.transform, false);

            GameObject existingCctv = GameObject.Find(cctvMatchNames[i]);
            if (existingCctv != null)
            {
                pointObj.transform.position = existingCctv.transform.position;
                pointObj.transform.rotation = existingCctv.transform.rotation;
            }
            else
            {
                pointObj.transform.position = fallbackPositions[i];
                pointObj.transform.LookAt(Vector3.zero);
            }

            createdZones[i] = new ZoneData
            {
                zoneName = zoneNames[i],
                cameraPoint = pointObj.transform,
                zoneButton = zBtn,
                currentOccupancy = occupancies[i],
                maxCapacity = capacities[i],
                peakHours = peakHoursList[i],
                graphValues = new float[] { 0.35f, 0.55f, 0.8f, 0.95f, 0.65f, 0.4f }
            };
        }

        // Auto-wire into ReferenceManager if present
        ReferenceManager refs = Object.FindFirstObjectByType<ReferenceManager>();
        if (refs != null)
        {
            Undo.RecordObject(refs, "Wire Zone UI Panel");
            refs.zoneUIPanel = panel;
            refs.zoneTitleText = titleText;
            refs.zoneOccupancySlider = slider;
            refs.zoneOccupancyText = occValue;
            refs.zonePeakHoursText = peakValue;
            refs.zoneGraphBars = bars;
            refs.closeZoneButton = closeBtn;
            refs.zones = createdZones;
            EditorUtility.SetDirty(refs);
        }

        panel.SetActive(false);
        Undo.RegisterCreatedObjectUndo(panel, "Create Zone UI Panel");
        Undo.RegisterCreatedObjectUndo(zoneBar, "Create Zone Buttons Bar");
        Selection.activeGameObject = panel;
        Debug.Log("Zone_UI_Panel, Zone_Buttons_Bar, and 4 Zone_Points created and wired into ReferenceManager!");
    }

    [MenuItem("Tools/Digital Twin/Create CCTV Switch Buttons")]
    public static void CreateCCTVSwitchButtons()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("No Canvas Found", "Please make sure a Canvas is in the active scene.", "OK");
            return;
        }

        GameObject oldSwitch = GameObject.Find("CCTV_Switch_Bar");
        if (oldSwitch != null) Undo.DestroyObjectImmediate(oldSwitch);

        GameObject switchBar = CreateUIObject("CCTV_Switch_Bar", canvas.transform);
        RectTransform barRect = switchBar.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(1f, 0.5f);
        barRect.anchorMax = new Vector2(1f, 0.5f);
        barRect.pivot = new Vector2(1f, 0.5f);
        barRect.anchoredPosition = new Vector2(-20f, 40f);
        barRect.sizeDelta = new Vector2(360f, 160f);

        GridLayoutGroup grid = switchBar.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(170f, 42f);
        grid.spacing = new Vector2(12f, 12f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;

        Button[] buttons = new Button[5];
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i] = CreateButton("Btn_CCTV_0" + (i + 1), switchBar.transform, "CCTV_0" + (i + 1), new Vector2(170f, 42f));
        }

        ReferenceManager refs = Object.FindFirstObjectByType<ReferenceManager>();
        if (refs != null)
        {
            Undo.RecordObject(refs, "Wire CCTV Switch Buttons");
            refs.cctvSwitchButtons = buttons;
            EditorUtility.SetDirty(refs);
        }

        Undo.RegisterCreatedObjectUndo(switchBar, "Create CCTV Switch Buttons");
        Selection.activeGameObject = switchBar;
        Debug.Log("CCTV_Switch_Bar created and wired into ReferenceManager.cctvSwitchButtons!");
    }

    static GameObject CreateCard(string name, Transform parent, float yPos, float height, Sprite uiSprite)
    {
        GameObject card = CreateUIObject(name, parent);
        RectTransform rect = card.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, yPos);
        rect.sizeDelta = new Vector2(-32f, height);

        Image bg = card.AddComponent<Image>();
        bg.sprite = uiSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.18f, 0.205f, 0.245f, 1f);
        return card;
    }

    static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static TMP_Text CreateText(string name, Transform parent, string content, float fontSize, FontStyles style, Color? color = null)
    {
        GameObject go = CreateUIObject(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color ?? Color.white;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        return tmp;
    }

    static void SetTopRect(RectTransform rect, float yPos, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, yPos);
        rect.sizeDelta = new Vector2(-40f, height);
    }

    static Button CreateButton(string name, Transform parent, string label, Vector2 size)
    {
        GameObject go = CreateUIObject(name, parent);
        go.GetComponent<RectTransform>().sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.25f, 0.28f, 0.34f, 1f);
        Button btn = go.AddComponent<Button>();

        TMP_Text txt = CreateText("Text", go.transform, label, 16, FontStyles.Bold);
        txt.alignment = TextAlignmentOptions.Center;
        RectTransform txtRect = txt.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        return btn;
    }

    static Slider CreateSlider(string name, Transform parent)
    {
        GameObject sliderObj = CreateUIObject(name, parent);
        Slider slider = sliderObj.AddComponent<Slider>();
        slider.interactable = false;

        GameObject bg = CreateUIObject("Background", sliderObj.transform);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.28f, 0.34f, 1f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        GameObject fillArea = CreateUIObject("Fill Area", sliderObj.transform);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = Vector2.zero;

        GameObject fill = CreateUIObject("Fill", fillArea.transform);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.20f, 0.80f, 0.45f, 1f);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        slider.fillRect = fillRect;
        return slider;
    }
}
