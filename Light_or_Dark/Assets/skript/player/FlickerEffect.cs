using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlickerEffect : MonoBehaviour
{
    public Light2D lightSource; // Ссылка на компонент Light2D. Присваивается в редакторе.
    public float flickerDuration = 0.5f; // Длительность мигания (в секундах).
    public float minInterval = 1f; // Минимальный интервал между миганиями (в секундах).
    public float maxInterval = 3f; // Максимальный интервал между миганиями (в секундах).
    public float minIntensity = 0.2f; //Минимальная интенсивность света во время мигания
    public float maxIntensity = 1f; //Максимальная интенсивность света во время мигания
    private float originalIntensity; // Исходная интенсивность света.
    private float timer; // Таймер, отсчитывающий время.
    private float nextFlickerTime; // Время до следующего мигания.

    private float previousXP;

    void Start()
    {
        if (lightSource == null) lightSource = GetComponent<Light2D>(); //Получаем компонент Light2D если он не присвоен
        if (lightSource == null)
        {
            Debug.LogError("Light2D component not found!");
            enabled = false;
            return;
        }
        originalIntensity = lightSource.intensity; //Запоминаем исходную интенсивность
        nextFlickerTime = Random.Range(minInterval, maxInterval); // Определяем время первого мигания

    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextFlickerTime)
        {
            StartFlicker(); // Запускаем мигание
            timer = 0; // Сбрасываем таймер.
            nextFlickerTime = Random.Range(minInterval, maxInterval); // Расчитываем промежуток следующего мигания
        }
                if (!PlayerDeath.isDead)
{
       // Получаем текущее значение опыта
        float currentXP = Healfing.Xp_Player;

        // Проверяем, уменьшилось ли значение опыта
        if (currentXP < previousXP)
        {
            // Логируем уменьшение опыта (замените этот код своим)
            //Debug.Log("Внимание! Опыт уменьшился. Предыдущее значение: " + previousXP + ", Текущее значение: " + currentXP);

            // Здесь можно выполнить дополнительные действия
           lightSource.intensity = Random.Range(0.275f, 0.75f);
           Invoke("EndFlicker", 0.12f); // Устанавливаем вызов функции EndFlicker через "flickerDuration" секунд.

        }

        // Обновляем предыдущее значение опыта для следующей итерации
        previousXP = currentXP;


}
    }

    void StartFlicker()
    {
        Invoke("EndFlicker", flickerDuration); // Устанавливаем вызов функции EndFlicker через "flickerDuration" секунд.
        lightSource.intensity = Random.Range(minIntensity, maxIntensity);  //Установим минимальную интенсивность во время мигания.
    }

    void EndFlicker()
    {
        lightSource.intensity = originalIntensity; // Вернем исходную интенсивность
    }
}
