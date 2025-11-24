using UnityEngine;

public class effect_prewazka : MonoBehaviour
{
 private Transform playerTransform; // Переменная для хранения Transform объекта Player
private GameObject player;
    void Start()
    {
    if (PlayerDeath.isDead)
    {
     Destroy(this.gameObject);
        enabled = false;
    }
        // Ищем объект с тегом "Player" и получаем его Transform
       player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            enabled = false; // Отключаем скрипт, чтобы избежать ошибок, если игрок не найден
            //Debug.LogError("Объект с тегом 'Player' не найден!");
            
        }
        
    }

    // Update вызывается каждый кадр
    void Update()
    {
            if (player == null)
        {
            enabled = false;
        }
        // Проверяем, что playerTransform существует
        if (playerTransform != null)
        {
            // Просто присваиваем текущую позицию объекта position игрока
            transform.position = playerTransform.position;
        }
    }
}
