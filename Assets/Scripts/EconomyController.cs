using BuildEditor;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using Random = System.Random;

public class EconomyController : MonoBehaviour
{
    [Range(0, CustomTime.HoursPerDay)] public float OpeningHour = 11;

    [Range(0, CustomTime.HoursPerDay)] public float ClosingHour = 18;

    [
        Range(0, 1000),
        Header("Define the number of time until a new customer arrives (in minutes)")
    ]
    public float SpawnDelay = 3f;

    [
        Range(0, 1000),
        Header("Define the number of time a customer requires to eat (in minutes)")
    ]
    public float TimeNeededToEat = 18f;

    [
        Header("----------------------------------------------------------------------------------")
    ]
    public GameObject GuestContainer;

    public GameObject PeoplePrefab;

    private TimeSystem timeSystem;
    private BuildManager buildManager;
    private FinancialManager financialManager;

    private float timer;

    // Start is called before the first frame update
    private void Start()
    {
        timeSystem = TimeSystem.GetInstance();
        buildManager = BuildManager.GetInstance();
        financialManager = FinancialManager.GetInstance();

        SpawnDelay = CustomTime.GetTimeInPercent(SpawnDelay / CustomTime.MinutesPerHour);
        TimeNeededToEat = CustomTime.GetTimeInPercent(TimeNeededToEat / CustomTime.MinutesPerHour);
    }

    // Update is called once per frame
    private void Update()
    {
        UpdateLocalGuests();
    }

    private void UpdateLocalGuests()
    {
        if (timeSystem.DayTime.Hours >= OpeningHour && timeSystem.DayTime.Hours <= ClosingHour)
        {
            timer = timeSystem.IncreaseTimer(timer);

            if (timer > SpawnDelay)
            {
                timer = 0;
                var random = new Random();
                var chairsTmp = buildManager.InSceneLevelObjects.FindAll(o => o.IsChair);
                var chairs = chairsTmp.Cast<ChairLevelObject>().ToList().FindAll(c => !c.Occupied);
                if (chairs.Count <= 0)
                {
                    return;
                }
                var index = random.Next(chairs.Count);
                var chair = chairs[index];
                chair.Occupied = true;
                chair.IsFixed = true;
                var model = Instantiate(PeoplePrefab, Vector3.zero, Quaternion.identity);
                model.transform.position = new Vector3(chair.transform.position.x, 0.13f, chair.transform.position.z);
                model.transform.rotation = chair.transform.rotation;
                model.transform.SetParent(GuestContainer.transform);
                StartCoroutine(LeaveRestaurant(chair, model));
            }
        }
    }

    private IEnumerator LeaveRestaurant(ChairLevelObject chair, GameObject guest)
    {
        yield return new WaitForSeconds(timeSystem.GetRealTimeInSeconds(TimeNeededToEat));
        Destroy(guest);
        chair.Occupied = false;
        chair.IsFixed = false;
        financialManager.ChangeBudget(1337);
    }
}