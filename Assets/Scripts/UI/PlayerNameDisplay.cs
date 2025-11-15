using System;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerNameDisplay : NetworkBehaviour
{
    [SerializeField] private PlayerStateDriver player;
    [SerializeField] private TMP_Text playerNameText;
    private void Start()
    {
        // PlayerStateDriver_OnPlayerNameChanged(string.Empty, string.Empty);
        //
        // if (IsOwner) return;
        
        PlayerStateDriver_OnPlayerNameChanged(string.Empty, player.playerName.Value);
        player.playerName.OnValueChanged += PlayerStateDriver_OnPlayerNameChanged;
    }

    private void PlayerStateDriver_OnPlayerNameChanged(FixedString32Bytes oldName, FixedString32Bytes newName)
    {
        playerNameText.SetText(newName.ToString());
    }

    private void OnDestroy()
    {
        player.playerName.OnValueChanged -= PlayerStateDriver_OnPlayerNameChanged;
    }
}
