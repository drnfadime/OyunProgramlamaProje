using UnityEngine;
using UnityEngine.SceneManagement;

public class AnaMenuController : MonoBehaviour
{
    public void OyunuBaslat()
    {
        SceneManager.LoadScene("UI_Sahnesi");
    }
}