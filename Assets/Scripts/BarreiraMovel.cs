using UnityEngine;

public class BarreiraMovel : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.75f;
    [SerializeField] private float velocidade = 0.7f;

    private Vector3 centro;

    private void Awake()
    {
        centro = transform.position;
    }

    private void Update()
    {
        float deslocamento = Mathf.Sin(Time.time * velocidade) * amplitude;
        transform.position = centro + Vector3.right * deslocamento;
    }
}
