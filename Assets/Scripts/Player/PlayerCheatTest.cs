using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerCheatTest : NetworkBehaviour
{
    [Header("Cheat")]
    public KeyCode cheatKey = KeyCode.T;
    public float advanceDistance = 20f;
    public float moveDuration = 0.2f;

    private Vector3 _predictedPosition;

    void Update()
    {
        if (Input.GetKeyDown(cheatKey))
        {
            if (NetworkManager.Singleton == null || IsOwner)
            {
                TryBigAdvance();
            }
        }
    }

    private void TryBigAdvance()
    {
        _predictedPosition = transform.position + transform.forward * advanceDistance;
        StartCoroutine(LocalAdvanceCoroutine(transform.position, _predictedPosition, moveDuration));
        Debug.Log($"[PlayerCheatTest] Predito para: {_predictedPosition}");
    }

    private IEnumerator LocalAdvanceCoroutine(Vector3 from, Vector3 to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            transform.position = Vector3.Lerp(from, to, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = to;
        Debug.Log($"[PlayerCheatTest] Movimento local finalizado em {transform.position}");
    }

    
}
