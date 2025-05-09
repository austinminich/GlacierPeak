using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;

public class HUD_CharacterPanel : MonoBehaviour
{
    [SerializeField] private Image _portrait;
    [SerializeField] private TMP_Text _level, _killStreak, _playerName;
    
    private HUD_Spell[] _spells;
    private HUD_Consumeable[] _consumes;
    private HUD_Bar[] _resources;

    //TODO: future update
    //HUD_Killstreak;

    private void Start()
    {
        _spells = GetComponentsInChildren<HUD_Spell>();
        _resources = GetComponentsInChildren<HUD_Bar>();
        _consumes = GetComponentsInChildren<HUD_Consumeable>();
    }

    private void FixedUpdate()
    {
        // Update all ui elements here
    }

}
