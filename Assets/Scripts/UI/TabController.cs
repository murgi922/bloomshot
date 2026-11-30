using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] TabImages;
    public GameObject[] Pages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActivateTab(0);
    }

    public void ActivateTab(int TabNo)
    {
        for(int i = 0; i < Pages.Length; i++)
        {
            Pages[i].SetActive(false);
            TabImages[i].color = Color.grey;
        }

        Pages[TabNo].SetActive(true);
        TabImages[TabNo].color = Color.white;
    }
}
