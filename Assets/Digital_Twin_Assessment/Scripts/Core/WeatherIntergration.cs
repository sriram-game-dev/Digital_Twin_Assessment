using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

public class WeatherIntergration : MonoBehaviour
{
    [Header("Location Coordinates")]
    public float latitude = 13.0827f;
    public float longitude = 80.2707f;

    [Header("Auto Refresh (Seconds)")]
    public float refreshInterval = 300f; // 5 minutes

    void Start()
    {
        if (refreshInterval > 0f)
        {
            InvokeRepeating(nameof(RefreshWeather), 0f, refreshInterval);
        }
        else
        {
            RefreshWeather();
        }
    }

    public void RefreshWeather()
    {
        StartCoroutine(FetchWeather());
        StartCoroutine(FetchAirQuality());
    }

    IEnumerator FetchWeather()
    {
        string lat = latitude.ToString(CultureInfo.InvariantCulture);
        string lon = longitude.ToString(CultureInfo.InvariantCulture);
        string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,relative_humidity_2m,weather_code";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                WeatherResponse data = JsonUtility.FromJson<WeatherResponse>(json);

                if (data != null && data.current != null && FunctionalManager.Instance != null)
                {
                    FunctionalManager.Instance.envTemperature = data.current.temperature_2m;
                    FunctionalManager.Instance.envHumidity = data.current.relative_humidity_2m;
                    FunctionalManager.Instance.envWeather = GetWeatherText(data.current.weather_code);
                    FunctionalManager.Instance.UpdateOverviewUI();
                }
            }
            else
            {
                Debug.LogError("Weather API Error: " + request.error);
            }
        }
    }

    IEnumerator FetchAirQuality()
    {
        string lat = latitude.ToString(CultureInfo.InvariantCulture);
        string lon = longitude.ToString(CultureInfo.InvariantCulture);
        string url = $"https://air-quality-api.open-meteo.com/v1/air-quality?latitude={lat}&longitude={lon}&current=us_aqi";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                AirQualityResponse data = JsonUtility.FromJson<AirQualityResponse>(json);

                if (data != null && data.current != null && FunctionalManager.Instance != null)
                {
                    FunctionalManager.Instance.envAirQuality = GetAirQualityText(data.current.us_aqi);
                    FunctionalManager.Instance.UpdateOverviewUI();
                }
            }
            else
            {
                Debug.LogError("Air Quality API Error: " + request.error);
            }
        }
    }

    string GetWeatherText(int code)
    {
        if (code == 0) return "Clear";
        if (code >= 1 && code <= 3) return "Cloudy";
        if (code == 45 || code == 48) return "Foggy";
        if ((code >= 51 && code <= 67) || (code >= 80 && code <= 82)) return "Rain";
        if (code >= 71 && code <= 77) return "Snow";
        if (code >= 95) return "Thunderstorm";
        return "Clear";
    }

    string GetAirQualityText(int aqi)
    {
        if (aqi <= 50) return $"Good ({aqi})";
        if (aqi <= 100) return $"Moderate ({aqi})";
        if (aqi <= 150) return $"Sensitive ({aqi})";
        if (aqi <= 200) return $"Unhealthy ({aqi})";
        if (aqi <= 300) return $"Very Unhealthy ({aqi})";
        return $"Hazardous ({aqi})";
    }
}

[System.Serializable]
public class WeatherResponse
{
    public CurrentWeather current;
}

[System.Serializable]
public class CurrentWeather
{
    public float temperature_2m;
    public float relative_humidity_2m;
    public int weather_code;
}

[System.Serializable]
public class AirQualityResponse
{
    public CurrentAirQuality current;
}

[System.Serializable]
public class CurrentAirQuality
{
    public int us_aqi;
}
