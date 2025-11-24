//Player.cs
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static int sila = 0;
    public GameObject bullet;
    public GameObject strengthMenu, highTemperature;
    public GameObject min, normal, max, ultraMax;  // UI отображающие уровень "силы"
    private bool isShooting = false;

    void Start()
    {
        Time.timeScale = 1;
        UpdateUI(); //Инициализация UI
    }

    void Update()
    {
        HandleTemperature(); //Контролируем температуру
        HandleShooting(); //Управление стрельбой
        HandleUI(); //Контролируем отображение UI
    }
    //Управление стрельбой и "силой" выстрела
    void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !cokol.in_cokol) {
            if (Wire_Controller.Test < 3035f) {
                 Instantiate(bullet, transform.position, Quaternion.identity);
                //TODO::Использовать ObjectPool для Light
                Time.timeScale = 0;
                strengthMenu.SetActive(true);
                isShooting = true;  // Захват инпута
            }
        }
          if (isShooting)
            UpdateSila();
        if (!Input.GetMouseButton(0)) {
            Time.timeScale = 1;
            strengthMenu.SetActive(false);
            isShooting = false;
        }
    }
       //Изменяем "силу" выстрела
    void UpdateSila(){
              float scrollInput = Input.GetAxis("Mouse ScrollWheel");
             if (scrollInput != 0)   //Минимизируем вызовы функции на изменение переменной
                sila = Mathf.Clamp(sila + (scrollInput > 0 ? -1 : 1), 1, 100);
    }
    //Обработка температуры и ее эффекты на "силу"
    void HandleTemperature()
    {
        highTemperature.SetActive(Wire_Controller.Test >= 3035f && isShooting);
        if (Wire_Controller.Approximate_Temperature > 3035f)
            sila = Mathf.Max(1, sila - 5);
    }
        //Обновление UI в зависимости от "силы"
    void HandleUI()
    {
        min.SetActive(sila <= 33);
        normal.SetActive(sila > 33 && sila < 66);
        max.SetActive(sila >= 66 && sila <= 95);   //Добавлено равенство для более плавного перехода
        ultraMax.SetActive(sila > 95);
    }
        //Инициализация состояний UI
    void UpdateUI()
    {
        min.SetActive(false);
        normal.SetActive(false);
        max.SetActive(false);
        ultraMax.SetActive(false);
       strengthMenu.SetActive(false);
        highTemperature.SetActive(false);
    }
}

        
    
