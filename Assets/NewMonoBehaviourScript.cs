using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject nesne;
    public GameObject kamera;
    public static int yukseklik = 5;
    public TextMeshProUGUI skorBoard;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, 100 * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Space) && Carpma.carpmasayisi <= 1 && sayac > 50)
        {
            sayac = 0;
            Instantiate(nesne, this.transform.position, this.transform.rotation);
            yukseklik++;
            this.transform.position = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
            //
            kamera.GetComponent<Camera>().fieldOfView += 3;
            skorBoard.text = (yukseklik - 5).ToString();
        }
        kamera.transform.position =
            Vector3.Lerp(kamera.transform.position,
            new Vector3(kamera.transform.position.x,
            yukseklik,
            kamera.transform.position.z),
            0.5f * Time.deltaTime);

    }
    int sayac = 150;

    private void FixedUpdate()
    {
        sayac++;


    }


}
