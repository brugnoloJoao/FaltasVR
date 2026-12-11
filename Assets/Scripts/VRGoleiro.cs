using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VRGoleiro : MonoBehaviour
{
    [SerializeField] private float amplitude = 2.8f; // Metros para cada lado.
    [SerializeField] private float alturaMergulho = 0.85f;
    [SerializeField] private float duracaoMergulho = 0.5f;

    private Rigidbody rb;
    private Vector3 centro;
    private Vector3 posicaoInicial;
    private float fator = 1f;
    private float atrasoMergulho;
    private float tempoMergulho;
    private float origemMergulhoX;
    private float alvoMergulhoX;
    private bool mergulhoAgendado;
    private bool mergulhando;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        centro = rb.position;
        posicaoInicial = centro;
    }

    public void ConfigurarRodada(int rodada)
    {
        fator = 1f;
        mergulhoAgendado = false;
        mergulhando = false;
        centro = posicaoInicial;
        rb.position = centro;
        transform.position = centro;
    }

    public void DefinirFator(float novoFator)
    {
        fator = novoFator;
    }

    public void AgendarMergulho(Vector3 destinoBola, float atraso)
    {
        alvoMergulhoX = Mathf.Clamp(destinoBola.x, centro.x - amplitude, centro.x + amplitude);
        atrasoMergulho = Mathf.Max(0f, atraso);
        mergulhoAgendado = true;
        mergulhando = false;
    }

    private void FixedUpdate()
    {
        if (mergulhoAgendado)
        {
            atrasoMergulho -= Time.fixedDeltaTime;
            if (atrasoMergulho <= 0f)
            {
                mergulhoAgendado = false;
                mergulhando = true;
                tempoMergulho = 0f;
                origemMergulhoX = rb.position.x;
            }
        }

        if (!mergulhando)
        {
            rb.MovePosition(centro);
            return;
        }

        tempoMergulho += Time.fixedDeltaTime * Mathf.Max(0.1f, fator);
        float progresso = Mathf.Clamp01(tempoMergulho / Mathf.Max(0.01f, duracaoMergulho));
        Vector3 posicao = centro;
        posicao.x = Mathf.Lerp(origemMergulhoX, alvoMergulhoX, progresso);
        posicao.y += Mathf.Sin(progresso * Mathf.PI) * alturaMergulho;
        rb.MovePosition(posicao);

        if (progresso >= 1f)
        {
            mergulhando = false;
            centro.x = alvoMergulhoX;
        }
    }
}
