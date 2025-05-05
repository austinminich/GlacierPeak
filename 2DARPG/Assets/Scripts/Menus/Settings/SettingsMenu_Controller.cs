using System.ComponentModel;
using HeathenEngineering.SteamworksIntegration;
using UnityEngine;
using UnityEngine.UIElements;

public class SettingsMenu_Controller : MonoBehaviour
{
    [SerializeField] private GameObject[] _subMenus;
    [SerializeField] private GameObject[] _tabs;
    
    private int _currSubMenuIndex;

    void Start()
    {
        // Grab all menus that the buttons SHOULD correspond to
        foreach (var scrollViews in _subMenus)
        {
            scrollViews.SetActive(false);
        }
        foreach (GameObject tab in _tabs)
        {
            tab.transform.Find("Image").gameObject.SetActive(false);
        }

        _subMenus[0].SetActive(true); // Graphics
        _tabs[0].transform.Find("Image").gameObject.SetActive(true);
        _currSubMenuIndex = 0;
    }

    public void ChangeSubMenu(int index) // index in lists. not sure how to fix this rn
    {
        _subMenus[_currSubMenuIndex].SetActive(false);
        _subMenus[index].SetActive(true);
        _tabs[_currSubMenuIndex].transform.Find("Image").gameObject.SetActive(false);
        _tabs[index].transform.Find("Image").gameObject.SetActive(true);
        _currSubMenuIndex = index;
    }
}
