using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum EstadoJogo
{
    Mirando,
    BolaEmJogo,
    Fim
}

public class FaltaManager : MonoBehaviour
{
    public static FaltaManager Instance { get; private set; }

    [Header("Referencias")]
    [SerializeField] private VRBola bola;
    [SerializeField] private VRGoleiro goleiro;
    [SerializeField] private Transform gol;
    [SerializeField] private Transform cameraVR;
    [SerializeField] private TMP_Text placarTexto;
    [SerializeField] private TMP_Text mensagemTexto;
    [SerializeField] private GameObject barreira;

    [Header("Power-ups")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    [SerializeField] private Transform[] pontosPowerUp;

    [Header("Regras e ajuste fino")]
    [SerializeField] private int totalTentativas = 5;
    [SerializeField] private float velocidadeBase = 18f;
    [SerializeField] private float multiplicadorForte = 1.4f;
    [SerializeField] private float desvioEfeito = 3.5f;
    [SerializeField] private float fatorGoleiroLento = 0.3f;
    [SerializeField] private float tempoMaxBola = 4f;
    [SerializeField] private float pausaEntreChutes = 2f;

    private EstadoJogo estado;
    private int tentativa, gols;
    private bool resultadoDefinido, temPowerUp;
    private bool golDuplo;
    private bool barreiraDesativada;
    private bool miraAssistida;
    private TipoPowerUp powerUpAtual;
    private readonly List<GameObject> orbes = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Reiniciar();
    }

    // ---------- Fluxo do jogo ----------
    private void Reiniciar()
    {
        gols = 0;
        tentativa = 0;
        ProximaTentativa();
    }

    private void ProximaTentativa()
    {
        tentativa++;
        if (tentativa > totalTentativas)
        {
            FimDeJogo();
            return;
        }

        bola.Resetar();
        goleiro.ConfigurarRodada(tentativa);
        SpawnarPowerUps();
        temPowerUp = false;
        golDuplo = false;
        miraAssistida = false;
        if (barreiraDesativada && barreira != null) barreira.SetActive(true);
        barreiraDesativada = false;
        resultadoDefinido = false;
        mensagemTexto.gameObject.SetActive(false);
        estado = EstadoJogo.Mirando;
        AtualizarPlacar();
    }

    private void FimDeJogo()
    {
        estado = EstadoJogo.Fim;
        LimparOrbes();
        mensagemTexto.text = $"Fim de jogo!\nVocê fez {gols} de {totalTentativas}\nClique para jogar de novo";
        mensagemTexto.gameObject.SetActive(true);
        AtualizarPlacar();
    }

    // Chamado pelo VRGazeInteractor quando o clique não coletou um orbe.
    public void AoClicarNoVazio()
    {
        if (estado == EstadoJogo.Mirando) Chutar();
        else if (estado == EstadoJogo.Fim) Reiniciar();
    }

    public bool PodeEscolherPosicaoFalta()
    {
        return estado == EstadoJogo.Mirando;
    }

    public void DefinirPosicaoFalta(Vector3 posicao)
    {
        if (estado == EstadoJogo.Mirando)
            bola.DefinirPosicaoInicial(posicao);
    }

    // ---------- Chute ----------
    private void Chutar()
    {
        estado = EstadoJogo.BolaEmJogo;
        resultadoDefinido = false;
        Vector3 origem = bola.transform.position;

        // Mira no ponto onde a direção do olhar cruza o plano do gol.
        Ray olhar = new Ray(cameraVR.position, cameraVR.forward);
        Plane planoGol = new Plane(Vector3.back, gol.position);
        Vector3 alvo = planoGol.Raycast(olhar, out float d) ? olhar.GetPoint(d) : olhar.GetPoint(30f);
        alvo.x = Mathf.Clamp(alvo.x, -10f, 10f);
        alvo.y = Mathf.Clamp(alvo.y, 0f, 5f);

        // O power-up armado é consumido neste chute.
        float velocidade = velocidadeBase;
        bool comEfeito = false;
        if (temPowerUp)
        {
            switch (powerUpAtual)
            {
                case TipoPowerUp.ChuteForte:
                    velocidade *= multiplicadorForte;
                    break;
                case TipoPowerUp.Efeito:
                    comEfeito = true;
                    break;
                case TipoPowerUp.GoleiroLento:
                    goleiro.DefinirFator(fatorGoleiroLento);
                    break;
                case TipoPowerUp.GolDuplo:
                    golDuplo = true;
                    break;
                case TipoPowerUp.BarreiraSome:
                    if (barreira != null)
                    {
                        barreira.SetActive(false);
                        barreiraDesativada = true;
                    }
                    break;
                case TipoPowerUp.MiraAssistida:
                    miraAssistida = true;
                    break;
            }

            temPowerUp = false;
        }

        if (miraAssistida)
        {
            alvo.x = Mathf.Clamp(alvo.x, -3.2f, 3.2f);
            alvo.y = Mathf.Clamp(alvo.y, 0.35f, 2.05f);
            miraAssistida = false;
        }

        // Compensa a gravidade para a bola chegar ao ponto mirado.
        float tempo = Vector3.Distance(origem, alvo) / velocidade;
        Vector3 mira = alvo + Vector3.up * (0.5f * Physics.gravity.magnitude * tempo * tempo);

        // O efeito desvia a bola no início e a curva a traz de volta ao alvo.
        Vector3 curva = Vector3.zero;
        if (comEfeito)
        {
            float lado = alvo.x >= origem.x ? 1f : -1f;
            mira += Vector3.right * lado * desvioEfeito;
            curva = Vector3.left * lado * (2f * desvioEfeito / (tempo * tempo));
        }

        bola.Chutar((mira - origem).normalized * velocidade, curva);
        goleiro.MergulharNaDirecao(alvo);
        AtualizarPlacar();
        StartCoroutine(AcompanharJogada());
    }

    private IEnumerator AcompanharJogada()
    {
        float limite = Time.time + tempoMaxBola;
        while (!resultadoDefinido && Time.time < limite)
            yield return null;

        if (!resultadoDefinido) Resolver("Pra fora!");
        if (barreiraDesativada && barreira != null)
        {
            barreira.SetActive(true);
            barreiraDesativada = false;
        }
        yield return new WaitForSeconds(pausaEntreChutes);
        ProximaTentativa();
    }

    // ---------- Resultados (chamados pela VRBola) ----------
    private bool Resolver(string mensagem)
    {
        if (estado != EstadoJogo.BolaEmJogo || resultadoDefinido) return false;

        resultadoDefinido = true;
        mensagemTexto.text = mensagem;
        mensagemTexto.gameObject.SetActive(true);
        return true;
    }

    public void RegistrarGol()
    {
        if (Resolver("GOOOOL!"))
        {
            gols += golDuplo ? 2 : 1;
            golDuplo = false;
            AtualizarPlacar();
        }
    }

    public void RegistrarDefesa()
    {
        Resolver("Defendeu o goleiro!");
    }

    public void RegistrarBarreira()
    {
        Resolver("Bateu na barreira!");
    }

    // ---------- Power-ups ----------
    public bool ReceberPowerUp(TipoPowerUp tipo)
    {
        if (estado != EstadoJogo.Mirando) return false;

        temPowerUp = true;
        powerUpAtual = tipo;
        AtualizarPlacar();
        return true;
    }

    private void SpawnarPowerUps()
    {
        LimparOrbes();
        foreach (Transform ponto in pontosPowerUp)
        {
            GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
            orbes.Add(Instantiate(prefab, ponto.position, Quaternion.identity));
        }
    }

    private void LimparOrbes()
    {
        foreach (GameObject o in orbes)
            if (o != null) Destroy(o);

        orbes.Clear();
    }

    // ---------- HUD ----------
    private void AtualizarPlacar()
    {
        string pu = temPowerUp ? NomePowerUp(powerUpAtual) : "nenhum";
        placarTexto.text = $"Chute {Mathf.Min(tentativa, totalTentativas)}/{totalTentativas}   Gols: {gols}\nPower-up: {pu}";
    }

    private string NomePowerUp(TipoPowerUp t)
    {
        switch (t)
        {
            case TipoPowerUp.ChuteForte: return "CHUTE FORTE";
            case TipoPowerUp.Efeito: return "EFEITO";
            case TipoPowerUp.GoleiroLento: return "GOLEIRO LENTO";
            case TipoPowerUp.GolDuplo: return "GOL DUPLO";
            case TipoPowerUp.BarreiraSome: return "BARREIRA SOME";
            default: return "MIRA ASSISTIDA";
        }
    }
}
