using UnityEngine;

public class BarreiraMovel : MonoBehaviour
{
    [SerializeField] private Rigidbody bola;
    [SerializeField] private Transform gol;
    [SerializeField, Min(0f), Tooltip("Distância em unidades Unity. Nesta cena, 1 unidade corresponde aproximadamente a 1 metro.")]
    private float distanciaDaBola = 9.15f;
    [SerializeField] private float amplitude = 0.75f;
    [SerializeField] private float velocidade = 0.7f;
    [SerializeField, Range(0f, 1f), Tooltip("Chance de a barreira pular quando a bola passa perto.")]
    private float chancePulo = 0.35f;
    [SerializeField, Min(0f)] private float alturaPulo = 1.1f;
    [SerializeField, Min(0.01f)] private float duracaoPulo = 0.5f;
    [SerializeField, Min(0.1f)] private float distanciaDeteccaoPulo = 2.5f;

    private float altura;
    private Vector3 origemCobranca;
    private Vector3 posicaoAnteriorBola;
    private bool cobrancaEmAndamento;
    private bool sorteioPuloFeito;
    private bool puloAtivo;
    private float inicioPulo;

    private void Awake()
    {
        altura = transform.position.y;
        if (bola != null)
        {
            origemCobranca = bola.position;
            posicaoAnteriorBola = bola.position;
        }
    }

    public void PrepararCobranca(Vector3 posicaoBola)
    {
        origemCobranca = posicaoBola;
        cobrancaEmAndamento = false;
        sorteioPuloFeito = false;
        puloAtivo = false;
        if (bola != null)
            posicaoAnteriorBola = bola.position;
    }

    private void Update()
    {
        if (bola == null || gol == null)
            return;

        if (cobrancaEmAndamento)
        {
            if (bola.linearVelocity.sqrMagnitude <= 0.0001f &&
                (bola.position - origemCobranca).sqrMagnitude <= 0.0001f)
                cobrancaEmAndamento = false;
        }
        else if (bola.linearVelocity.sqrMagnitude > 0.01f)
        {
            cobrancaEmAndamento = true;
        }
        else
        {
            origemCobranca = bola.position;
        }

        Vector3 origem = cobrancaEmAndamento ? origemCobranca : bola.position;
        Vector3 direcaoGol = Vector3.ProjectOnPlane(gol.position - origem, Vector3.up);
        float distanciaAteGol = direcaoGol.magnitude;
        if (distanciaAteGol <= 0.001f)
            return;

        direcaoGol /= distanciaAteGol;
        Vector3 lateral = Vector3.Cross(Vector3.up, direcaoGol).normalized;

        // Mantém a barreira antes do gol, mesmo em cobranças mais próximas.
        float distanciaMaxima = Mathf.Max(0f, distanciaAteGol - 0.5f);
        float distancia = Mathf.Min(distanciaDaBola, distanciaMaxima);

        float alcanceLateral = Mathf.Min(amplitude, distancia);
        float deslocamentoLateral = Mathf.Sin(Time.time * velocidade) * alcanceLateral;
        // Compensa o movimento lateral para conservar a distância configurada à bola.
        float distanciaFrontal = Mathf.Sqrt(Mathf.Max(0f, distancia * distancia - deslocamentoLateral * deslocamentoLateral));

        Vector3 posicao = origem + direcaoGol * distanciaFrontal + lateral * deslocamentoLateral;
        float elevacao = 0f;
        if (puloAtivo)
        {
            float progressoPulo = Mathf.Clamp01((Time.time - inicioPulo) / duracaoPulo);
            elevacao = Mathf.Sin(progressoPulo * Mathf.PI) * alturaPulo;
            if (progressoPulo >= 1f)
                puloAtivo = false;
        }
        posicao.y = altura + elevacao;
        transform.position = posicao;

        if (cobrancaEmAndamento && !sorteioPuloFeito)
        {
            float distanciaHorizontal = DistanciaHorizontalSegmento(posicaoAnteriorBola, bola.position, posicao);
            if (distanciaHorizontal <= distanciaDeteccaoPulo)
            {
                sorteioPuloFeito = true;
                if (Random.value < chancePulo)
                {
                    puloAtivo = true;
                    inicioPulo = Time.time;
                }
            }
        }

        posicaoAnteriorBola = bola.position;
    }

    private static float DistanciaHorizontalSegmento(Vector3 inicio, Vector3 fim, Vector3 ponto)
    {
        inicio = Vector3.ProjectOnPlane(inicio, Vector3.up);
        fim = Vector3.ProjectOnPlane(fim, Vector3.up);
        ponto = Vector3.ProjectOnPlane(ponto, Vector3.up);
        Vector3 segmento = fim - inicio;
        float t = segmento.sqrMagnitude > 0.0001f
            ? Mathf.Clamp01(Vector3.Dot(ponto - inicio, segmento) / segmento.sqrMagnitude)
            : 0f;
        return Vector3.Distance(ponto, inicio + segmento * t);
    }
}
