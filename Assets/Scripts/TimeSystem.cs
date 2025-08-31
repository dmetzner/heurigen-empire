using UnityEngine;
using UnityEngine.Events;

public class TimeSystem : MonoBehaviour
{
    #region Singleton

    private static TimeSystem _instance;

    public static TimeSystem GetInstance()
    {
        return _instance;
    }

    #endregion Singleton

    public Light Sun;

    [Range(1, float.MaxValue)] public float SecondsPerDay = 60f;

    [Range(0, CustomTime.HoursPerDay)] public float TimeOfSunrise = 6;

    [Range(0, CustomTime.HoursPerDay)] public float TimeOfSunset = 21;

    [Range(0, CustomTime.HoursPerDay)] public float StartTime = 5;

    [Range(0.1f, 100)] public float TimeMultiplicator = 1;

    private readonly UnityEvent newDayEvent = new UnityEvent();
    private float currentTime;
    private float sunshineSecondsPerDay;
    private float sunEulerAngle;
    public CustomTime DayTime { get; } = new CustomTime();

    public void SubscribeToNewDayEvent(UnityAction callback)
    {
        newDayEvent.AddListener(callback);
    }

    public bool IsNight()
    {
        return currentTime < TimeOfSunrise / CustomTime.HoursPerDay
               || currentTime > TimeOfSunset / CustomTime.HoursPerDay;
    }

    public float IncreaseTimer(float timer)
    {
        timer += (Time.deltaTime / (SecondsPerDay)) * TimeMultiplicator;
        return timer;
    }

    public float GetRealTimeInSeconds(float timer)
    {
        //return CustomTime.GetTimeInSeconds(timer) / SecondsPerDay;
        return SecondsPerDay / TimeMultiplicator * timer;
    }

    private void UpdateTime()
    {
        currentTime = IncreaseTimer(currentTime);
        if (!(currentTime >= 1))
        {
            return;
        }

        currentTime = 0;
        DayTime.IncrementDays();
        newDayEvent.Invoke();
    }

    private void UpdateSun()
    {
        if (IsNight() || Mathf.Approximately(sunshineSecondsPerDay, 0))
        {
            sunEulerAngle = 0;
            Sun.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        }
        else
        {
            // Euler angles for daylight must be between 0 and 180 degree else it is dark
            sunEulerAngle += Time.deltaTime / sunshineSecondsPerDay;
            Sun.transform.localRotation = Quaternion.Euler(sunEulerAngle * 180, 0, 0);
        }
    }

    private void Initialize()
    {
        var sunshineHours = Mathf.Clamp(TimeOfSunset - TimeOfSunrise, 0, CustomTime.HoursPerDay);
        sunshineSecondsPerDay = (SecondsPerDay / CustomTime.HoursPerDay) * sunshineHours;
        currentTime = StartTime / CustomTime.HoursPerDay;
        if (!IsNight())
        {   // we have to spawn the sun already in the middle of the map without a sunrise ;)
            sunEulerAngle = (StartTime - TimeOfSunrise) / sunshineHours;
        }
    }

    #region UnityEvents

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        Initialize();
    }

    private void Update()
    {
        UpdateTime();
        UpdateSun();
        DayTime.UpdateTime(currentTime);
    }

    #endregion UnityEvents
}