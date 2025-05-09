using TMPro;
using UnityEngine;

public abstract class HUD_Bar : MonoBehaviour
{
    [SerializeField] protected GameObject _resourceBar;
    protected TMP_Text _resourceText;

    virtual protected void Start()
    {
        if (_resourceBar != null) {
            _resourceText = _resourceBar.GetComponentInChildren<TMP_Text>();
            if (_resourceText == null) { Debug.Log($"{this.name} TMP_Text doesn't exist!"); }
        } else { Debug.LogWarning($"{this.name} PlayerHealthBar not found!"); }
    }
}
