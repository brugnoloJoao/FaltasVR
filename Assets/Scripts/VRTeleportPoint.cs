using UnityEngine;

public class VRTeleportPoint : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform destination;
    [SerializeField] private Vector3 posicaoBola;

    public void Teleport()
    {
        if (player == null || destination == null)
        {
            Debug.LogWarning("Player ou Destination nao configurado.");
            return;
        }

        if (FaltaManager.Instance == null || !FaltaManager.Instance.PodeEscolherPosicaoFalta())
            return;

        player.position = destination.position;
        FaltaManager.Instance.DefinirPosicaoFalta(posicaoBola);
        Debug.Log("Teleporte realizado para: " + destination.name);
    }
}
