using UnityEngine;
using System.Collections;

public class LightFlicker1 : MonoBehaviour
{
    public HardLight2D hardLight; // Ссылка на компонент HardLight2D
    public float flickerDuration = 0.5f; // Длительность импульса мигания (половина времени)
    public float minInterval = 1f; // Минимальный интервал между импульсами
    public float maxInterval = 3f; // Максимальный интервал между импульсами
    public float minIntensity = 0.2f; // Минимальная яркость во время мигания
    public float maxIntensity = 1f; // Минимальная яркость во время мигания

    private float originalIntensity;
    private float timer;
    private float nextFlickerTime;
    private float previousXP;

    void Start()
    {
        //Получаем компонент, если он не присвоен
        if (hardLight == null)
            hardLight = GetComponent<HardLight2D>();

        if (hardLight == null)
        {
            Debug.LogError("HardLight2D not found!");
            enabled = false;
            return;
        }
        //Сохраняем исходную яркость
        // Предполагаем, что в HardLight2D есть поле Intensity, которое отвечает за яркость
        originalIntensity = hardLight.Intensity;
        //Создаем время следующего импульса
        nextFlickerTime = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= nextFlickerTime)
        {
            StartCoroutine(Flicker());
            timer = 0f;
            nextFlickerTime = Random.Range(minInterval, maxInterval);
        }

        if (!PlayerDeath.isDead)
{
       // Получаем текущее значение опыта
        float currentXP = Healfing.Xp_Player;

        // Проверяем, уменьшилось ли значение опыта
        if (currentXP < previousXP)
        {
            // Логируем уменьшение опыта (замените этот код своим)
           // Debug.Log("Внимание! Опыт уменьшился. Предыдущее значение: " + previousXP + ", Текущее значение: " + currentXP);

            // Здесь можно выполнить дополнительные действия
            hardLight.Intensity = Random.Range(0.325f, 0.47f);
            Invoke("EndFlicker", 0.21f); // Устанавливаем вызов функции EndFlicker через "flickerDuration" секунд.

        }

        // Обновляем предыдущее значение опыта для следующей итерации
        previousXP = currentXP;


}
    }
    //Корутина с миганием
    IEnumerator Flicker()
    {
        // Предполагаем, что для изменения яркости нужно менять Intensity
        hardLight.Intensity = Random.Range(minIntensity, maxIntensity); // Уменьшаем до базовой яркости

        yield return new WaitForSeconds(flickerDuration);
        //Возвращаем прежнюю яркость
        hardLight.Intensity = originalIntensity;
    }
}
