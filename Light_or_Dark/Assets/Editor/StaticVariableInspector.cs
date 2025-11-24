using UnityEngine;
using UnityEditor;

//Этот класс - скрипт редактора, отвечающий за отображение интерфейса в инспекторе.
[CustomEditor(typeof(MonoBehaviour))] // Применяется ко всем MonoBehaviour скриптам.
public class StaticVariableInspector : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI(); // Отображаем стандартный инспектор MonoBehaviour.

        var type = target.GetType(); // Получаем тип выбранного объекта в инспекторе.

        // Перебираем все статические поля, включая public и non-public.
        foreach (var field in type.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
        {
            // Определяем тип поля и, соответственно, создаем нужный GUI элемент для его редактирования.
            if (field.FieldType == typeof(int))
            {
                int newValue = EditorGUILayout.IntField(field.Name + " (Static)", (int)field.GetValue(null)); // Получаем текущее значение и отображаем поле ввода int.
                field.SetValue(null, newValue); // Обновляем значение статической переменной.
            }
            //Можно добавить обработку других типов данных (float, bool, string и т.д.) аналогичным образом.
        }
    }
}

