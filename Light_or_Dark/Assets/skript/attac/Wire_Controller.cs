//Wire_Controller.cs
using UnityEngine;
using UnityEngine.UI;

public class Wire_Controller : MonoBehaviour
{
    public float maxTemperature = 3041f;
    public float normalTemperature = 1500f;
    public float speed = 10f;
    public float coolingRate = 1f;
    public float walkTest = 1f;  //Убрали неиспользуемые константы

    public Text temperatureText;
    public Text plusTemperatureText;
    public Text percentText;

    public static float Test = 1500f; // Текущая температура
    public static float Approximate_Temperature;  //Будущая "предполагаемая"

    [Range(0, 1)]
    public float randomTempRange = 0.05f;  //Вынесли в инспектор для изменения рандомного "повышения" температуры
    private float realTemperature;
    private float plusTemperature;
    private float coolingTimer = 0f;

    void Start() { realTemperature = normalTemperature; }
    void Update()
    {
        HandleInput();
        SimulateTemperature();
        UpdateUI();
    }

    //Обновление температуры на основе действий
    void HandleInput()
    {
        if (Input.GetMouseButton(0))    //Оптимизация множества вычислений
        {
            plusTemperature = Player.sila * 11.55f;
            Approximate_Temperature = Test + plusTemperature;
        }

        if (Input.GetKeyUp(KeyCode.Mouse0) && Test < 3035f)   // Убрали лишние вызовы ф-ции
        {
            Test += plusTemperature + Random.Range(0f, 5f);
            Test = Mathf.Clamp(Test, 1486f, maxTemperature);
        }
    }
        //Симуляция изменение температуры
    void SimulateTemperature()
    {
        realTemperature = Mathf.MoveTowards(realTemperature, Test, speed * Time.deltaTime);
        realTemperature = Mathf.Clamp(realTemperature, 1486f, 3039f);

        coolingTimer += Time.deltaTime;
        if (coolingTimer >= coolingRate)
        {
            float coolingAmount = walkTest;
            if (Test >= 2511f) coolingAmount = walkTest * 2f;
            else if (Test > 1998f) coolingAmount = walkTest * 1.5f;

            Test -= coolingAmount;
            Test = Mathf.Clamp(Test, 1486f, maxTemperature);
            realTemperature += Random.Range(-randomTempRange, randomTempRange);  // Более контролируемый рамдом
            coolingTimer = 0f;
        }
    }
    void UpdateUI()//Обновляем UI
    {
        percentText.text = Player.sila.ToString("0");
        temperatureText.text = realTemperature.ToString("0");
       plusTemperatureText.text = plusTemperature.ToString("0.0");
    }
}
