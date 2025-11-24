using UnityEngine;

public class Light_skail : MonoBehaviour
{
     public HardLight2D hardLight;
    public float intensityMultiplier = 2f;
    public float intensityDivider = 100f;
    public float minRange = 0.01f; // Минимальный радиус, чтобы избежать нулевых или околонулевых значений

     private float y;
    private float i;


    private bool mousePressed = true;

    void Start()
    {
        hardLight = GetComponent<HardLight2D>();
        if (hardLight == null)
        {
            Debug.LogError("HardLight2D component not found!");
            enabled = false; // Отключаем скрипт
        }
    }

    void Update()
    {
        if (Input.GetMouseButton(0) == false)
        {
            mousePressed = false;
        }

        if (mousePressed && hardLight != null)
        {
        
            float intensity = Player.sila * 2f;
            float calculatedIntensity = intensity / 100f;


            calculatedIntensity = Mathf.Clamp(calculatedIntensity, minRange, 3f); // Важно clamp-ить!

            // Дополнительная проверка valid-ности полученного значения
            if (!float.IsNaN(calculatedIntensity) && !float.IsInfinity(calculatedIntensity))
            {
                 

                 hardLight.Range = calculatedIntensity;

            }
            else
            {
                Debug.LogWarning("Invalid calculatedIntensity value: " + calculatedIntensity + ". Range not updated.");
            }
        }
    }
}