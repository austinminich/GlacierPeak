using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [SerializeField] private GameObject _playerHealthBar, _playerEnergyBar;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public static void SetHealth(string currHealth, string maxHealth)
    {
        var text = Instance._playerHealthBar.GetComponent<TMP_Text>();
        text.text = $"{currHealth}/{maxHealth}";
    }

    public static void SetEnergy(string currEnergy, string maxEnergy)
    {
        var text = Instance._playerEnergyBar.GetComponentInChildren<TMP_Text>();
        text.text = $"{currEnergy}/{maxEnergy}";
    }

}
