using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TypewriterEffect : MonoBehaviour
{
    public float delay = 0.05f; // Задержка между символами
    private string fullText; // Полный текст для отображения
    private string currentText = ""; // Текущий отображаемый текст
    private Text textBox; // Ссылка на UI Text компонент

    void Awake()
    {
        textBox = GetComponent<Text>();
        fullText = textBox.text; // Запоминаем полный текст
        textBox.text = ""; // Очищаем текст в начале
    }

    void OnEnable() // Запускаем эффект при активации объекта
    {
        currentText = ""; // Сброс текста при повторной активации
        StartCoroutine(ShowText());
    }

    IEnumerator ShowText()
    {
        for (int i = 0; i < fullText.Length; i++)
        {
            currentText = fullText.Substring(0, i + 1); // Добавляем символ
            textBox.text = currentText; // Обновляем UI Text
            yield return new WaitForSeconds(delay); // Ждем
        }
    }

    void OnDisable(){
       StopAllCoroutines();
        textBox.text = fullText; // Показываем скролл перед отключением
    }
}
