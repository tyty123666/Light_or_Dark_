using UnityEngine;

public class Damag_zons : MonoBehaviour
{
    public int damag = 1; // Урон, наносимый за раз.
    public float damageInterval = 1f; // Как часто наносить урон (в секундах).

    private float timer = 0f; // Внутренний таймер.
    private bool isInsideTrigger = false; // Флаг, показывающий, находится ли игрок в зоне.
    private bool hasTakenInitialDamage = false;
    public static bool damags = false;
    public GameObject effekt_Damag;
 

    void Start()
    {
        // Инициализируем предыдущее значение опыта
       
    }
    void Update()
    {


        
        // Проверяем, находится ли игрок в зоне поражения.
        if (isInsideTrigger)
        {
        
            // Увеличиваем таймер на время, прошедшее с последнего кадра.
            timer += Time.deltaTime;

            // Если таймер превысил интервал между нанесением урона...
            if (timer >= damageInterval)
            {
                // Отнимаем здоровье у игрока. предполагается, что Healfing.Xp_Player статический
                
                Healfing.Xp_Player -= damag;  // Наносим урон
                Instantiate(effekt_Damag, transform.position, Quaternion.identity);
                timer = 0f;  // Сбрасываем таймер
                hasTakenInitialDamage = true;//устанавливаем флак что урон после касания нанесен
                // Сбрасываем таймер для следующего цикла урона.
                timer = 0f;
            }

        }

    }

    // Вызывается, когда коллайдер с триггером сталкивается с другим коллайдером.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, является ли вошедший объект игроком (по тегу).
        if (other.gameObject.CompareTag("collider_player"))
        {
            // Устанавливаем флаг, что игрок находится в зоне поражения.

            isInsideTrigger = true;
            if (!hasTakenInitialDamage)//если при касании урон не нанесен
             {
                Healfing.Xp_Player -= damag; // Наносим урон при входе в зону.
                Instantiate(effekt_Damag, transform.position, Quaternion.identity);
                hasTakenInitialDamage = true;//устанавливаем флак что урон при касании нанесен
             }

        }
    }

    // Вызывается, когда коллайдер с триггером перестает сталкиваться с другим коллайдером.
    void OnTriggerExit2D(Collider2D other)
    {
        // Проверяем, является ли вышедший объект игроком (по тегу).
        if (other.gameObject.CompareTag("collider_player"))
        {
            // Сбрасываем флаг, что игрок больше не находится в зоне поражения.
            isInsideTrigger = false; // Игрок вышел из зоны.    
            timer = 0f;//обнуляем таймер
            hasTakenInitialDamage = false;//сбрасываем что нанесен урон

            // Сбрасываем таймер, чтобы избежать немедленного нанесения урона при повторном входе.
            timer = 0f;
        }
    }
}
