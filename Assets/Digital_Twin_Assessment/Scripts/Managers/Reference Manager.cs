using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReferenceManager : MonoBehaviour
{
    public static ReferenceManager Instance;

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

    [Header("Overview Panel & Tooltip")]
    public GameObject factoryOverviewPanel;
    public Button closeOverviewButton;
    public Button mainTooltipButton;
    public GameObject mainTooltipObject;

    [Header("Facility Overview (Info_Card)")]
    public TMP_Text footfallTodayText;
    public TMP_Text occupancyDataText;
    public TMP_Text currentOccupancyText;
    public TMP_Text facilityStatusText;

    [Header("Environment Sensors (Environment_Sensor_Card)")]
    public TMP_Text envTemperatureText;
    public TMP_Text envHumidityText;
    public TMP_Text envWeatherText;
    public TMP_Text envAirQualityText;

    [Header("Camera")]
    public Camera mainCamera;
    public Transform orbitTarget;

    [Header("Phase 2 - Interior / Roof-Lift View")]
    public Transform interiorCameraPoint;
    public Transform[] roofParts;
    public float roofLiftHeight = 15f;
    public GameObject interiorLights;
    public GameObject interiorInfoPanel;

    [Header("Phase 3 - Zone / Station Views")]
    public ZoneData[] zones;
    public GameObject zoneUIPanel;
    public TMP_Text zoneTitleText;
    public Slider zoneOccupancySlider;
    public TMP_Text zoneOccupancyText;
    public TMP_Text zonePeakHoursText;
    public Image[] zoneGraphBars;
    public Button closeZoneButton;

    [Header("CCTV Viewpoints")]
    public GameObject cctvCameraObject;
    public GameObject cctvPanel;
    public TMP_Text cctvTitleText;
    public Button indoorButton;
    public Button homeButton;
    public ZoneCameraAngle[] cctvCameras;
    public Button[] cctvSwitchButtons;
    public Button resetCameraButton;
}

[System.Serializable]
public class ZoneData
{
    public string zoneName = "Assembly Zone";
    public Transform cameraPoint;
    public Button zoneButton;
    public int currentOccupancy = 45;
    public int maxCapacity = 80;
    public string peakHours = "10:00 AM - 2:00 PM";
    [Range(0f, 1f)]
    public float[] graphValues = new float[] { 0.3f, 0.5f, 0.8f, 0.95f, 0.7f, 0.4f };
}

[System.Serializable]
public class ZoneCameraAngle
{
    public string cameraId = "CCTV_01";
    public Transform cameraPoint;
    public float pitch = 25f;
    public float yaw = 45f;
    public Button cameraIconButton;
}
