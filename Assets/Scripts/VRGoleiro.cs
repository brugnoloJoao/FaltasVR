using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VRGoleiro : MonoBehaviour
{
    [SerializeField] private float amplitude = 2.8f; // Metros para cada lado.
    [SerializeField] private float velocidadeBase = 1.6f;
    [SerializeField] private float aumentoPorRodada = 0.25f;
    [SerializeField] private float alturaMergulho = 0.85f;
    [SerializeField] private float distanciaMergulho = 1.35f;
    [SerializeField] private float duracaoMergulho = 0.5f;

    private Rigidbody rb;
    private Vector3 centro;
    private float fase;
    private float velocidade;
    private float fator = 1f;
    private float tempoMergulho;
    private float ladoMergulho;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        centro = rb.position;
        velocidade = velocidadeBase;
    }

    public void ConfigurarRodada(int rodada)
    {
        velocidade = velocidadeBase + (rodada - 1) * aumentoPorRodada;
        fator = 1f;
    }

    public void DefinirFator(float novoFator)
    {
        fator = novoFator;
    }

    public void MergulharNaDirecao(Vector3 destinoBola)
    {
        ladoMergulho = destinoBola.x >= rb.position.x ? 1f : -1f;
        tempoMergulho = Mathf.Max(0.01f, duracaoMergulho);
    }

    private void FixedUpdate()
    {
        fase += Time.fixedDeltaTime * velocidade * fator;
        Vector3 posicao = centro + Vector3.right * (Mathf.Sin(fase) * amplitude);
        if (tempoMergulho > 0f)
        {
            float progresso = 1f - tempoMergulho / Mathf.Max(0.01f, duracaoMergulho);
            posicao.x = Mathf.Clamp(posicao.x + ladoMergulho * distanciaMergulho * progresso,
                centro.x - amplitude, centro.x + amplitude);
            posicao.y += Mathf.Sin(progresso * Mathf.PI) * alturaMergulho;
            tempoMergulho -= Time.fixedDeltaTime;
        }
        rb.MovePosition(posicao);
    }
}
