using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [SerializeField] private HUD_CharacterPanel _charPanel;
    [SerializeField] private HUD_Minimap _minimap;
    [SerializeField] private HorizontalLayoutGroup _partyMemberSpace;
    
    private HUD_PartyMember[] _partyMembers;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_charPanel == null) { Debug.LogError($"{this.name} CharacterPanel is missing in inspector!"); }
        if (_partyMemberSpace == null) { Debug.LogError($"{this.name} Horizontal layout group for party is missing in inspector!"); }
        if (_minimap == null) { Debug.LogError($"{this.name} minimap is missing in inspector!"); }
    }


    

}
