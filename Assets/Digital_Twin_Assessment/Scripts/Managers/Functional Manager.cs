using UnityEngine;

public class FunctionalManager : MonoBehaviour
{
    public static FunctionalManager Instance;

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
        SetupButtons();
        UpdateOverviewUI();
    }

    void SetupButtons()
    {
        ReferenceManager refs = ReferenceManager.Instance;
        if (refs == null) return;

        if (refs.closeOverviewButton != null)
        {
            refs.closeOverviewButton.onClick.AddListener(HideOverviewPanel);
        }

        if (refs.mainTooltipButton != null)
        {
            refs.mainTooltipButton.onClick.AddListener(ToggleOverviewPanel);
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
}
