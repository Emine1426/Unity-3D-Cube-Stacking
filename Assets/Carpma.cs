using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Carpma : MonoBehaviour
{
    public Button yenidenBaslat;
    public static int carpmasayisi = 0;

    void Start()
    {
        Time.timeScale = 1;
        carpmasayisi = 0;
        yenidenBaslat.gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision c)
    {
        int skorum = NewMonoBehaviourScript.yukseklik - 5;
        carpmasayisi++;

        if (carpmasayisi > 1)
        {
            GameObject[] kupler = GameObject.FindGameObjectsWithTag("kup");

            foreach (GameObject k in kupler)
            {
                k.SetActive(false);
            }

            yenidenBaslat.gameObject.SetActive(true);
            Time.timeScale = 0;

            if (PlayerPrefs.GetInt("skor") < skorum)
                PlayerPrefs.SetInt("skor", skorum);
        }
    }

    public void yeniden()
    {
        Time.timeScale = 1;
        carpmasayisi = 0;
        NewMonoBehaviourScript.yukseklik = 5;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}