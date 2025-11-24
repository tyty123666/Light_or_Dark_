using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Rendering;

public class PlayerDeath : MonoBehaviour
{
    public int nambe_scen = 0;
    public GameObject Died;
    public GameObject Dead_men;
    public GameObject Player;
    public GameObject[] objectsToEnableOnDeath;
    public GameObject[] objectsToDisableOnDeath;

    public static bool isDead = false;
    private bool canRestart = false;




    void Start()
    {
        Died.SetActive(false);
        Player.SetActive(true);
        Dead_men.SetActive(false);


    }

    void Update()
    {

        if ((Input.GetKeyDown(KeyCode.P) || Healfing.Xp_Player <= 0) && !isDead)
        {
            Die();
        }

        if (isDead && canRestart && Input.anyKeyDown)
        {
            RestartScene();
        }
    }

    public void Die()
    {
        isDead = true;

        //меняем освещение


        Died.SetActive(true);
        Player.SetActive(false);
        Dead_men.SetActive(true);

        foreach (GameObject obj in objectsToEnableOnDeath)
        {
            if (obj != null) obj.SetActive(true);
        }

        foreach (GameObject obj in objectsToDisableOnDeath)
        {
            if (obj != null) obj.SetActive(false);
        }

        StartCoroutine(EnableRestartAfterDelay(2f));
    }

    IEnumerator EnableRestartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        canRestart = true;
    }

    void RestartScene()
    {
        isDead = false;
        canRestart = false;
        Healfing.Xp_Player = 10;
  
        SceneManager.LoadScene(nambe_scen);



           Died.SetActive(false);
        Player.SetActive(true);
        Dead_men.SetActive(false);

        foreach (GameObject obj in objectsToEnableOnDeath)
        {
            if (obj != null) obj.SetActive(false);
        }

        foreach (GameObject obj in objectsToDisableOnDeath)
        {
            if (obj != null) obj.SetActive(true);
        }



    }
}
