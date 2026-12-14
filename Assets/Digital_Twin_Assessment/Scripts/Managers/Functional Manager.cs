using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FunctionalManager : MonoBehaviour
{
    public static FunctionalManager Instance;
    public static event Action<string> ON_CameraFeed_CLICK;

    [Header("Facility Data (Overview)")]
    public int footfallToday = 1248;
    public int currentOccupancy = 342;
    public int maxCapacity = 500;
    public string facilityStatus = "Operational";

    [Header("Environment Sensor Data")]
    public float envTemperature = 22.5f;
    public float envHumidity = 48f;
    public string envWeather = "Clear";
    public string envAirQuality = "Good";

    [Header("Camera Settings")]
    public float cameraMoveSpeed = 5f;
    public float orbitSpeed = 3f;
    public float cctvMaxYawAngle = 45f;
    public float zoomSpeed = 5f;
    public float minZoomDistance = 10f;
    public float maxZoomDistance = 80f;

    private Vector3 defaultCamPosition;
    private Quaternion defaultCamRotation;

    private bool isMovingCamera = false;
    private Vector3 targetCamPosition;
    private Quaternion targetCamRotation;
    private bool isInCCTVMode = false;
    private bool isInZoneMode = false;
    private float cctvBasePitch = 0f;
    private float cctvBaseYaw = 0f;
    private float cctvCurrentYawOffset = 0f;
    private bool isRoofLifted = false;
    private Vector3[] defaultRoofPositions;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SendCameraFeedToWeb(string cameraId);
#endif

    private GameObject cctvZoneOverviewObj;
    private Button[] cctvCardButtons;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        SaveDefaultCamera();
        SaveDefaultRoofPositions();

        // Start in Home / Exterior view
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null)
        {
            if (refs.mainTooltipObject == null)
            {
                refs.mainTooltipObject = GameObject.Find("WorldSpace_Canvas (1)");
                if (refs.mainTooltipObject == null) refs.mainTooltipObject = GameObject.Find("Tool tip");
            }

            if (refs.cctvCameraObject == null) refs.cctvCameraObject = refs.cctvPanel;
            if (refs.homeButton == null) refs.homeButton = refs.resetCameraButton;

            // Auto-find Home Button / Indoor Button across the Canvas if still unassigned
            Transform uiRoot = refs.factoryOverviewPanel != null && refs.factoryOverviewPanel.transform.parent != null
                ? refs.factoryOverviewPanel.transform.parent
                : refs.factoryOverviewPanel != null ? refs.factoryOverviewPanel.transform : null;

            if (uiRoot != null)
            {
                foreach (Button btn in uiRoot.GetComponentsInChildren<Button>(true))
                {
                    if (btn.name == "Home Button")
                    {
                        if (refs.homeButton == null) refs.homeButton = btn;
                        btn.onClick.AddListener(ResetCameraToHome);
                    }
                    else if (btn.name == "Indoor Button")
                    {
                        if (refs.indoorButton == null) refs.indoorButton = btn;
                    }
                }
            }

            if (refs.cctvCameraObject != null) refs.cctvCameraObject.SetActive(false);
            if (refs.cctvPanel != null) refs.cctvPanel.SetActive(false);
            if (refs.interiorInfoPanel != null) refs.interiorInfoPanel.SetActive(false);
            if (refs.zoneUIPanel != null) refs.zoneUIPanel.SetActive(false);
            if (refs.indoorButton != null) refs.indoorButton.gameObject.SetActive(true);
            if (refs.homeButton != null) refs.homeButton.gameObject.SetActive(false);
        }

        SetupButtons();
        SetupCCTVCardButtons();
        UpdateOverviewUI();
        if (cctvZoneOverviewObj != null) cctvZoneOverviewObj.SetActive(false);
        lightSwitch(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            QuitApplication();
        }

        MoveCameraSmoothly();
        HandleZoneLook360();
        MoveRoofPartsSmoothly();
    }

    void SaveDefaultRoofPositions()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null) return;

        // Auto-find roof meshes if not assigned in Inspector
        if (refs.roofParts == null || refs.roofParts.Length == 0)
        {
            string[] defaultNames = { "Roof_Slab", "Roof_Stacks", "LoadingBay_Roof" };
            List<Transform> found = new List<Transform>();
            foreach (string roofName in defaultNames)
            {
                GameObject obj = GameObject.Find(roofName);
                if (obj != null) found.Add(obj.transform);
            }
            refs.roofParts = found.ToArray();
        }

        defaultRoofPositions = new Vector3[refs.roofParts.Length];
        for (int i = 0; i < refs.roofParts.Length; i++)
        {
            if (refs.roofParts[i] != null)
            {
                defaultRoofPositions[i] = refs.roofParts[i].position;
            }
        }
    }

    void SaveDefaultCamera()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null && refs.mainCamera != null)
        {
            defaultCamPosition = refs.mainCamera.transform.position;
            defaultCamRotation = refs.mainCamera.transform.rotation;
        }
    }

    void SetupButtons()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null) return;

        if (refs.closeOverviewButton != null)
        {
            refs.closeOverviewButton.onClick.AddListener(QuitApplication);
        }

        if (refs.mainTooltipButton != null)
        {
            refs.mainTooltipButton.onClick.AddListener(ToggleOverviewPanel);
        }

        if (refs.homeButton != null)
        {
            refs.homeButton.onClick.RemoveListener(ResetCameraToHome);
            refs.homeButton.onClick.AddListener(ResetCameraToHome);
        }

        if (refs.resetCameraButton != null && refs.resetCameraButton != refs.homeButton)
        {
            refs.resetCameraButton.onClick.RemoveListener(ResetCameraToHome);
            refs.resetCameraButton.onClick.AddListener(ResetCameraToHome);
        }

        if (refs.cctvSwitchButtons != null)
        {
            for (int i = 0; i < refs.cctvSwitchButtons.Length; i++)
            {
                int index = i;
                if (refs.cctvSwitchButtons[i] != null)
                {
                    refs.cctvSwitchButtons[i].onClick.AddListener(() => SelectCCTVCamera(index));
                }
            }
        }

        if (refs.indoorButton != null)
        {
            refs.indoorButton.onClick.AddListener(EnterIndoorView);
        }

        if (refs.closeZoneButton != null)
        {
            refs.closeZoneButton.onClick.AddListener(CloseZoneUI);
        }

        if (refs.zoneUIPanel != null)
        {
            foreach (Button btn in refs.zoneUIPanel.GetComponentsInChildren<Button>(true))
            {
                if (btn.name == "Zone_Home_Button") btn.onClick.AddListener(ResetCameraToHome);
                else if (btn.name == "Zone_Interior_Button") btn.onClick.AddListener(EnterIndoorView);
            }
        }

        if (refs.zones != null)
        {
            for (int i = 0; i < refs.zones.Length; i++)
            {
                int index = i;
                Button btn = refs.zones[i].zoneButton;
                if (btn != null)
                {
                    btn.onClick.AddListener(() => SelectZone(index));
                }
            }
        }

        if (refs.cctvCameras != null)
        {
            for (int i = 0; i < refs.cctvCameras.Length; i++)
            {
                int index = i;
                Button btn = refs.cctvCameras[i].cameraIconButton;
                if (btn != null)
                {
                    btn.onClick.AddListener(() => SelectCCTVCamera(index));
                }
            }
        }
    }

    public void UpdateOverviewUI()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null) return;

        // Calculate occupancy percentage
        int occupancyPercent = maxCapacity > 0
            ? Mathf.RoundToInt((float)currentOccupancy / maxCapacity * 100f)
            : 0;

        // Facility Overview card
        if (refs.footfallTodayText != null)
            refs.footfallTodayText.text = footfallToday.ToString("N0");

        if (refs.occupancyDataText != null)
            refs.occupancyDataText.text = occupancyPercent + "%";

        if (refs.currentOccupancyText != null)
            refs.currentOccupancyText.text = currentOccupancy + " / " + maxCapacity;

        if (refs.facilityStatusText != null)
            refs.facilityStatusText.text = facilityStatus;

        // Environment Sensor card
        if (refs.envTemperatureText != null)
            refs.envTemperatureText.text = envTemperature.ToString("F1") + " °C";

        if (refs.envHumidityText != null)
            refs.envHumidityText.text = envHumidity.ToString("F0") + "%";

        if (refs.envWeatherText != null)
            refs.envWeatherText.text = envWeather;

        if (refs.envAirQualityText != null)
            refs.envAirQualityText.text = envAirQuality;
    }

    public void ShowOverviewPanel()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null && refs.factoryOverviewPanel != null)
            refs.factoryOverviewPanel.SetActive(true);
    }

    public void HideOverviewPanel()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null && refs.factoryOverviewPanel != null)
            refs.factoryOverviewPanel.SetActive(false);
    }

    public void ToggleOverviewPanel()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.factoryOverviewPanel == null) return;

        bool isActive = refs.factoryOverviewPanel.activeSelf;
        refs.factoryOverviewPanel.SetActive(!isActive);
    }

    // --- Phase 2: Interior / Roof-Lift View ---

    public void lightSwitch(bool isOn)
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null && refs.interiorLights != null)
        {
            refs.interiorLights.SetActive(isOn);
        }
    }

    public void EnterIndoorView()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null) return;

        isRoofLifted = true;
        isInZoneMode = false;
        isInCCTVMode = false;

        // Re-enable all CCTV card buttons when entering Interior overview
        SetActiveCCTVCardButton(-1);
        UpdateCCTVTitle("Camera Zone");

        // Move camera to Interior_Point if assigned
        if (refs.mainCamera != null && refs.interiorCameraPoint != null)
        {
            targetCamPosition = refs.interiorCameraPoint.position;
            targetCamRotation = refs.interiorCameraPoint.rotation;
            isMovingCamera = true;
        }

        lightSwitch(true);

        if (refs.factoryOverviewPanel != null) refs.factoryOverviewPanel.SetActive(false);
        if (refs.zoneUIPanel != null) refs.zoneUIPanel.SetActive(false);
        if (refs.interiorInfoPanel != null) refs.interiorInfoPanel.SetActive(true);
        if (refs.cctvCameraObject != null) refs.cctvCameraObject.SetActive(true);
        if (refs.cctvPanel != null) refs.cctvPanel.SetActive(true);
        if (cctvZoneOverviewObj != null) cctvZoneOverviewObj.SetActive(true);
        if (refs.mainTooltipObject != null) refs.mainTooltipObject.SetActive(false);
        if (refs.indoorButton != null) refs.indoorButton.gameObject.SetActive(false);
        if (refs.homeButton != null) refs.homeButton.gameObject.SetActive(true);
    }

    void SetupCCTVCardButtons()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.cctvCameras == null) return;

        Transform searchRoot = refs.factoryOverviewPanel != null && refs.factoryOverviewPanel.transform.parent != null
            ? refs.factoryOverviewPanel.transform.parent
            : refs.factoryOverviewPanel != null ? refs.factoryOverviewPanel.transform : transform.root;

        Transform cctvCardTransform = null;
        foreach (Transform t in searchRoot.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "CCTV_Camera_Zone_Overview")
            {
                cctvZoneOverviewObj = t.gameObject;
            }
            else if (t.name == "CCTV_Card")
            {
                cctvCardTransform = t;
            }
        }

        // Auto-find cctvTitleText & Close Button on Top_Card
        Transform titleRoot = cctvZoneOverviewObj != null ? cctvZoneOverviewObj.transform
            : (refs.cctvPanel != null ? refs.cctvPanel.transform : null);
        if (titleRoot != null)
        {
            Transform topCard = titleRoot.Find("Top_Card");
            if (topCard != null)
            {
                if (refs.cctvTitleText == null)
                {
                    refs.cctvTitleText = topCard.GetComponentInChildren<TMP_Text>(true);
                }

                Transform closeObj = topCard.Find("Close Button");
                if (closeObj != null)
                {
                    Button closeBtn = closeObj.GetComponent<Button>();
                    if (closeBtn != null) closeBtn.onClick.AddListener(QuitApplication);
                }
            }
        }

        if (cctvZoneOverviewObj != null)
        {
            CanvasGroup cg = cctvZoneOverviewObj.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }

            // Ensure background/panel images inside CCTV_Camera_Zone_Overview don't block clicks
            foreach (Image img in cctvZoneOverviewObj.GetComponentsInChildren<Image>(true))
            {
                if (img.GetComponent<Button>() == null) img.raycastTarget = false;
            }
        }

        if (cctvCardTransform != null)
        {
            foreach (Image img in cctvCardTransform.GetComponentsInChildren<Image>(true))
            {
                if (img.GetComponent<Button>() == null) img.raycastTarget = false;
            }

            cctvCardButtons = cctvCardTransform.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < cctvCardButtons.Length; i++)
            {
                if (i < refs.cctvCameras.Length)
                {
                    int index = i;
                    cctvCardButtons[i].interactable = true;
                    Image btnImg = cctvCardButtons[i].GetComponent<Image>();
                    if (btnImg != null) btnImg.raycastTarget = true;
                    cctvCardButtons[i].onClick.AddListener(() => SelectCCTVCamera(index));
                    TMP_Text label = cctvCardButtons[i].GetComponentInChildren<TMP_Text>(true);
                    if (label != null) label.text = "CCTV_0" + (i + 1);
                }
                else
                {
                    cctvCardButtons[i].gameObject.SetActive(false);
                }
            }
        }
    }

    void SetActiveCCTVCardButton(int activeIndex)
    {
        UpdateButtonArrayState(cctvCardButtons, activeIndex);
        if (ReferenceManager.Instance != null)
        {
            UpdateButtonArrayState(ReferenceManager.Instance.cctvSwitchButtons, activeIndex);
        }
    }

    void UpdateButtonArrayState(Button[] buttons, int activeIndex)
    {
        if (buttons == null) return;
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null)
            {
                bool isCurrent = (i == activeIndex);
                buttons[i].interactable = !isCurrent;

                TMP_Text label = buttons[i].GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    Color c = label.color;
                    c.a = isCurrent ? 0.35f : 1f;
                    label.color = c;
                }
            }
        }
    }

    void MoveRoofPartsSmoothly()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.roofParts == null || defaultRoofPositions == null) return;

        for (int i = 0; i < refs.roofParts.Length; i++)
        {
            if (refs.roofParts[i] == null) continue;

            // Make sure roof parts are visible while lowering back down
            if (!isRoofLifted && !refs.roofParts[i].gameObject.activeSelf)
            {
                refs.roofParts[i].gameObject.SetActive(true);
            }

            Vector3 target = isRoofLifted
                ? defaultRoofPositions[i] + Vector3.up * refs.roofLiftHeight
                : defaultRoofPositions[i];

            refs.roofParts[i].position = Vector3.Lerp(
                refs.roofParts[i].position,
                target,
                Time.deltaTime * cameraMoveSpeed
            );

            // Hide roof parts once lifted so top-down Interior_Point has a clear view
            if (isRoofLifted && Vector3.Distance(refs.roofParts[i].position, target) < 0.5f)
            {
                refs.roofParts[i].gameObject.SetActive(false);
            }
        }
    }

    // --- Phase 3: Zone / Station Views ---

    public void SelectZone(int index)
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.zones == null) return;
        if (index < 0 || index >= refs.zones.Length) return;

        ZoneData zone = refs.zones[index];

        // Keep roof ON in Zone view so interior ceiling is visible
        RestoreRoofImmediately();

        // Center camera on the zone
        if (refs.mainCamera != null && zone.cameraPoint != null)
        {
            Vector3 euler = zone.cameraPoint.rotation.eulerAngles;
            cctvBasePitch = euler.x;
            cctvBaseYaw = euler.y;
            cctvCurrentYawOffset = 0f;

            targetCamPosition = zone.cameraPoint.position;
            targetCamRotation = zone.cameraPoint.rotation;
            isMovingCamera = true;
            isInCCTVMode = false;
            isInZoneMode = true;
        }

        // Turn off Camera UI, Factory Overview & Tooltip; open ZoneUI
        if (refs.mainTooltipObject != null) refs.mainTooltipObject.SetActive(false);
        if (refs.factoryOverviewPanel != null) refs.factoryOverviewPanel.SetActive(false);
        if (refs.cctvCameraObject != null) refs.cctvCameraObject.SetActive(false);
        if (refs.cctvPanel != null) refs.cctvPanel.SetActive(false);
        if (cctvZoneOverviewObj != null) cctvZoneOverviewObj.SetActive(false);
        if (refs.zoneUIPanel != null) refs.zoneUIPanel.SetActive(true);
        if (refs.zoneTitleText != null) refs.zoneTitleText.text = zone.zoneName;
        if (refs.zonePeakHoursText != null) refs.zonePeakHoursText.text = zone.peakHours;

        if (refs.zoneOccupancySlider != null)
        {
            refs.zoneOccupancySlider.maxValue = zone.maxCapacity > 0 ? zone.maxCapacity : 1;
            refs.zoneOccupancySlider.value = zone.currentOccupancy;
        }

        if (refs.zoneOccupancyText != null)
        {
            refs.zoneOccupancyText.text = zone.currentOccupancy + " / " + zone.maxCapacity;
        }

        if (refs.zoneGraphBars != null && zone.graphValues != null)
        {
            for (int i = 0; i < refs.zoneGraphBars.Length; i++)
            {
                if (refs.zoneGraphBars[i] != null)
                {
                    float val = i < zone.graphValues.Length ? zone.graphValues[i] : 0f;
                    refs.zoneGraphBars[i].fillAmount = Mathf.Clamp01(val);
                }
            }
        }
    }

    public void CloseZoneUI()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null && refs.zoneUIPanel != null)
        {
            refs.zoneUIPanel.SetActive(false);
        }

        if (isRoofLifted && refs != null && refs.interiorCameraPoint != null)
        {
            targetCamPosition = refs.interiorCameraPoint.position;
            targetCamRotation = refs.interiorCameraPoint.rotation;
            isMovingCamera = true;
            isInCCTVMode = false;
        }
        else
        {
            ResetCameraToHome();
        }
    }

    // --- Phase 4: Camera / CCTV Viewpoints ---

    public void SelectCCTVCamera(int index)
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.mainCamera == null || refs.cctvCameras == null) return;
        if (index < 0 || index >= refs.cctvCameras.Length) return;

        ZoneCameraAngle cam = refs.cctvCameras[index];
        if (cam.cameraPoint != null)
        {
            cctvBasePitch = cam.pitch;
            cctvBaseYaw = cam.yaw;
            cctvCurrentYawOffset = 0f;

            targetCamPosition = cam.cameraPoint.position;
            targetCamRotation = Quaternion.Euler(cctvBasePitch, cctvBaseYaw, 0f);
            isMovingCamera = true;
            isInCCTVMode = true;
            isInZoneMode = false;
        }

        // Turn OFF CCTV_Camera icons in CCTV camera view; keep camera panel ON
        if (refs.cctvCameraObject != null) refs.cctvCameraObject.SetActive(false);
        if (refs.cctvPanel != null) refs.cctvPanel.SetActive(true);
        if (cctvZoneOverviewObj != null) cctvZoneOverviewObj.SetActive(true);

        // Disable current camera button on right-side UI; enable all others
        SetActiveCCTVCardButton(index);
        UpdateCCTVTitle(cam.cameraId);

        // Keep roof ON in CCTV view so interior ceiling is visible
        RestoreRoofImmediately();

        if (refs.mainTooltipObject != null) refs.mainTooltipObject.SetActive(false);

        ON_CameraFeed_CLICK?.Invoke(cam.cameraId);
        Debug.Log("ON_CameraFeed_CLICK: " + cam.cameraId);

#if UNITY_WEBGL && !UNITY_EDITOR
        SendCameraFeedToWeb(cam.cameraId);
#endif
    }

    public void ResetCameraToHome()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.mainCamera == null) return;

        targetCamPosition = defaultCamPosition;
        targetCamRotation = defaultCamRotation;
        isMovingCamera = true;
        isInCCTVMode = false;
        isInZoneMode = false;
        SetActiveCCTVCardButton(-1);
        UpdateCCTVTitle("Camera Zone");

        // Lower roof & turn off interior lights
        isRoofLifted = false;
        lightSwitch(false);

        if (refs.cctvCameraObject != null) refs.cctvCameraObject.SetActive(false);
        if (refs.cctvPanel != null) refs.cctvPanel.SetActive(false);
        if (cctvZoneOverviewObj != null) cctvZoneOverviewObj.SetActive(false);
        if (refs.interiorInfoPanel != null) refs.interiorInfoPanel.SetActive(false);
        if (refs.zoneUIPanel != null) refs.zoneUIPanel.SetActive(false);
        if (refs.mainTooltipObject != null) refs.mainTooltipObject.SetActive(true);
        if (refs.indoorButton != null) refs.indoorButton.gameObject.SetActive(true);
        if (refs.homeButton != null) refs.homeButton.gameObject.SetActive(false);

        ShowOverviewPanel();
    }

    void RestoreRoofImmediately()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        isRoofLifted = false;
        if (refs == null || refs.roofParts == null || defaultRoofPositions == null) return;

        for (int i = 0; i < refs.roofParts.Length; i++)
        {
            if (refs.roofParts[i] != null)
            {
                refs.roofParts[i].position = defaultRoofPositions[i];
                refs.roofParts[i].gameObject.SetActive(true);
            }
        }
    }

    void MoveCameraSmoothly()
    {
        if (!isMovingCamera) return;

        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.mainCamera == null) return;

        Transform cam = refs.mainCamera.transform;
        cam.position = Vector3.Lerp(cam.position, targetCamPosition, Time.deltaTime * cameraMoveSpeed);
        cam.rotation = Quaternion.Slerp(cam.rotation, targetCamRotation, Time.deltaTime * cameraMoveSpeed);

        if (Vector3.Distance(cam.position, targetCamPosition) < 0.05f &&
            Quaternion.Angle(cam.rotation, targetCamRotation) < 0.5f)
        {
            cam.position = targetCamPosition;
            cam.rotation = targetCamRotation;
            isMovingCamera = false;
        }
    }

    void HandleZoneLook360()
    {
        if (isMovingCamera) return;
        if (!isInZoneMode && !isInCCTVMode) return;

        // Ignore mouse input if pointer is over UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null || refs.mainCamera == null) return;
        if (Mouse.current == null) return;

        Transform cam = refs.mainCamera.transform;

        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            float yaw = delta.x * orbitSpeed * 0.1f;

            // Constrained Y-axis pan in both CCTV and Zone modes
            cctvCurrentYawOffset = Mathf.Clamp(cctvCurrentYawOffset + yaw, -cctvMaxYawAngle, cctvMaxYawAngle);
            cam.rotation = Quaternion.Euler(cctvBasePitch, cctvBaseYaw + cctvCurrentYawOffset, 0f);
        }
    }

    void UpdateCCTVTitle(string title)
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs != null && refs.cctvTitleText != null)
        {
            refs.cctvTitleText.text = title;
        }
    }

    public void QuitApplication()
    {
        Debug.Log("Closing Application...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
