using UnityEngine;
using UnityEngine.UI;
public class TabController : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActivateTab(0);
    }
    public void ActivateTab(int tabNo)
    {
        for (int i = 0; i < tabImages.Length; i++)
        {
            tabImages[i].color = new Color(1, 1, 1, 0.5f);
            pages[i].SetActive(false);
        }
        tabImages[tabNo].color = new Color(1, 1, 1, 1);
        pages[tabNo].SetActive(true);
    }
}
