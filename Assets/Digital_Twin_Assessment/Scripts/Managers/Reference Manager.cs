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
}
