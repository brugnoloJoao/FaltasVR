using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum EstadoJogo
{
    Menu,
    Mirando,
    EscolhendoPrecisao,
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
    [SerializeField] private Transform jogador;
    [SerializeField] private Renderer limitesCampo;
    [SerializeField] private Transform cameraVR;
    [SerializeField] private TMP_Text placarTexto;
    [SerializeField] private TMP_Text mensagemTexto;
    [SerializeField] private GameObject barreira;
    [SerializeField] private BarraForcaVR barraForca;
    [SerializeField] private IndicadorPrecisaoVR indicadorPrecisao;
    [SerializeField] private MenuInicialVR menuInicial;
    [SerializeField] private GameObject personagemPersonalizadoPrefab;
    [SerializeField] private GameObject vfxExplosaoBarreira;

    [Header("Power-ups")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    [SerializeField] private Transform[] pontosPowerUp;

    [Header("Regras e ajuste fino")]
    [SerializeField] private int totalTentativas = 5;
    [SerializeField, Min(0f)] private float velocidadeBase = 24f;
    [SerializeField] private float multiplicadorForte = 3f;
    [SerializeField, Min(0f), Tooltip("Antecedência máxima do pulo do goleiro antes da bola chegar ao plano do gol.")]
    private float antecedenciaMergulhoGoleiro = 0.45f;
    [SerializeField] private float desvioEfeito = 3.5f;
    [SerializeField] private float fatorGoleiroLento = 0.3f;
    [SerializeField] private float tempoMaxBola = 4f;
    [SerializeField] private float pausaEntreChutes = 2f;
    [Header("Posição aleatória da cobrança")]
    [SerializeField, Min(0f)] private float distanciaMinimaBatedorGol = 17f;
    [SerializeField, Min(0f)] private float distanciaMaximaBatedorGol = 23f;
    [SerializeField, Min(0f)] private float distanciaJogadorBola = 3f;
    [SerializeField, Min(0f)] private float margemLimiteCampo = 0.75f;
    [Header("Precisão do chute")]
    [SerializeField, Min(0f), Tooltip("Desvio horizontal máximo, em unidades Unity, quando a aura está no tamanho máximo.")]
    private float desvioMaximoHorizontalPrecisao = 2f;
    [SerializeField, Min(0f), Tooltip("Desvio lateral aleatório adicional do power-up Chute Forte, em unidades Unity.")]
    private float desvioAdicionalChuteForte = 0.35f;
    [Header("Surpresa no chute")]
    [SerializeField, Range(0f, 1f), Tooltip("Chance de a barra saltar para uma força aleatória no instante do chute.")]
    private float chancePuloDaForcaNoChute = 0.2f;

    private EstadoJogo estado;
    private int tentativa, gols;
    private bool resultadoDefinido, temPowerUp;
    private bool golDuplo;
    private bool barreiraDesativada;
    private bool miraAssistida;
    private TipoPowerUp powerUpAtual;
    private float multiplicadorForcaSelecionado = 1f;
    private float escalaTempoAntesDoMenu = 1f;
    private readonly List<GameObject> orbes = new List<GameObject>();
    private Vector3 posicaoLocalPlacar;
    private Vector3 posicaoLocalMensagem;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        estado = EstadoJogo.Menu;
        escalaTempoAntesDoMenu = Time.timeScale;
        Time.timeScale = 0f;
        posicaoLocalPlacar = placarTexto.transform.localPosition;
        posicaoLocalMensagem = mensagemTexto.transform.localPosition;
        placarTexto.gameObject.SetActive(false);
        mensagemTexto.gameObject.SetActive(false);
        if (menuInicial != null)
            menuInicial.DefinirVisibilidade(true);
        else
            Debug.LogError("MenuInicialVR não está ligado ao FaltaManager.", this);
    }

    private void LateUpdate()
    {
        if (cameraVR == null)
            return;

        // Mantém o HUD nivelado e preso à direção horizontal do olhar. Ao inclinar
        // a cabeça para baixo, os textos não acompanham a rotação até atravessar o chão.
        Vector3 frenteHorizontal = Vector3.ProjectOnPlane(cameraVR.forward, Vector3.up);
        if (frenteHorizontal.sqrMagnitude < 0.0001f && jogador != null)
            frenteHorizontal = Vector3.ProjectOnPlane(jogador.forward, Vector3.up);
        if (frenteHorizontal.sqrMagnitude < 0.0001f)
            return;

        Quaternion rotacaoNivelada = Quaternion.LookRotation(frenteHorizontal.normalized, Vector3.up);
        AtualizarPosicaoHud(placarTexto.transform, posicaoLocalPlacar, rotacaoNivelada);
        AtualizarPosicaoHud(mensagemTexto.transform, posicaoLocalMensagem, rotacaoNivelada);
    }

    private void AtualizarPosicaoHud(Transform texto, Vector3 deslocamentoLocal, Quaternion rotacaoNivelada)
    {
        texto.SetPositionAndRotation(cameraVR.position + rotacaoNivelada * deslocamentoLocal, rotacaoNivelada);
    }

    private void OnDestroy()
    {
        if (estado == EstadoJogo.Menu)
            Time.timeScale = escalaTempoAntesDoMenu;
    }

    public void IniciarJogo()
    {
        IniciarJogo(true, true);
    }

    public void IniciarJogo(bool usarModeloBarreira, bool usarModeloGoleiro)
    {
        if (estado != EstadoJogo.Menu)
            return;

        if (usarModeloBarreira)
            AplicarModeloPersonalizado(barreira != null ? barreira.transform : null, true);
        if (usarModeloGoleiro)
            AplicarModeloPersonalizado(goleiro != null ? goleiro.transform : null, false);

        if (menuInicial != null)
            menuInicial.DefinirVisibilidade(false);
        Time.timeScale = escalaTempoAntesDoMenu;
        placarTexto.gameObject.SetActive(true);
        Reiniciar();
    }

    private void AplicarModeloPersonalizado(Transform alvo, bool formarBarreira)
    {
        if (alvo == null || personagemPersonalizadoPrefab == null)
        {
            Debug.LogWarning("O prefab Character do Football Essentials 3D não está configurado; será mantido o modelo clássico.", this);
            return;
        }

        Renderer[] renderizadoresAntigos = alvo.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderizadoresAntigos.Length; i++)
            renderizadoresAntigos[i].enabled = false;
        MeshFilter[] malhasAntigas = alvo.GetComponentsInChildren<MeshFilter>(true);
        for (int i = 0; i < malhasAntigas.Length; i++)
            malhasAntigas[i].sharedMesh = null;

        Transform modelos = alvo.Find("Modelos Football Essentials 3D");
        if (modelos == null)
        {
            GameObject container = new GameObject("Modelos Football Essentials 3D");
            modelos = container.transform;
            modelos.SetParent(alvo, false);
        }

        int quantidade = formarBarreira ? 5 : 1;
        for (int i = 0; i < quantidade; i++)
        {
            GameObject personagem = Instantiate(personagemPersonalizadoPrefab, modelos, false);
            personagem.name = formarBarreira ? "Jogador da barreira " + (i + 1) : "Goleiro customizável";
            personagem.transform.localPosition = formarBarreira
                ? new Vector3((i - 2) * 0.6f, 0f, 0f)
                : new Vector3(0f, -1f, 0f);
            personagem.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            personagem.transform.localScale = Vector3.one * (formarBarreira ? 5.3f : 6.3f);

            MonoBehaviour controladorAsset = personagem.GetComponent("Player") as MonoBehaviour;
            if (controladorAsset != null)
            {
                personagem.SendMessage("ChangeCloth", SendMessageOptions.DontRequireReceiver);
                controladorAsset.enabled = false;
            }

            CapsuleCollider colisor = personagem.GetComponent<CapsuleCollider>();
            if (colisor != null)
                colisor.enabled = false;
            Rigidbody corpo = personagem.GetComponent<Rigidbody>();
            if (corpo != null)
            {
                corpo.isKinematic = true;
                corpo.useGravity = false;
                corpo.detectCollisions = false;
            }

        }
    }

    public bool PodeColetarPowerUps => estado == EstadoJogo.Mirando;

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
        PosicionarCobrancaAleatoria();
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
        multiplicadorForcaSelecionado = 1f;
        if (barraForca != null) barraForca.DefinirVisibilidade(true);
        if (indicadorPrecisao != null) indicadorPrecisao.DefinirVisibilidade(false);
        AtualizarPlacar();
    }

    private void FimDeJogo()
    {
        estado = EstadoJogo.Fim;
        if (barraForca != null) barraForca.DefinirVisibilidade(false);
        if (indicadorPrecisao != null) indicadorPrecisao.DefinirVisibilidade(false);
        LimparOrbes();
        mensagemTexto.text = $"Fim de jogo!\nVocê fez {gols} de {totalTentativas}\nClique para jogar de novo";
        mensagemTexto.gameObject.SetActive(true);
        AtualizarPlacar();
    }

    // Chamado pelo VRGazeInteractor quando o clique não coletou um orbe.
    public void AoClicarNoVazio()
    {
        if (estado == EstadoJogo.Mirando) ConfirmarForca();
        else if (estado == EstadoJogo.EscolhendoPrecisao) Chutar();
        else if (estado == EstadoJogo.Fim) Reiniciar();
    }

    private void ConfirmarForca()
    {
        multiplicadorForcaSelecionado = barraForca != null ? barraForca.MultiplicadorAtual : 1f;
        if (barraForca != null) barraForca.DefinirVisibilidade(false);
        if (indicadorPrecisao != null) indicadorPrecisao.DefinirVisibilidade(true);

        estado = EstadoJogo.EscolhendoPrecisao;
        mensagemTexto.gameObject.SetActive(false);
        AtualizarPlacar();
    }

    private void PosicionarCobrancaAleatoria()
    {
        Vector3 direcaoGol = Vector3.ProjectOnPlane(gol.position - bola.transform.position, Vector3.up);
        if (direcaoGol.sqrMagnitude <= 0.0001f)
            return;

        direcaoGol.Normalize();
        Vector3 direcaoAfastamento = -direcaoGol;
        float distanciaMaxima = distanciaMaximaBatedorGol;

        if (limitesCampo != null)
        {
            Bounds limites = limitesCampo.bounds;
            float limiteX = DistanciaAteLimite(gol.position.x, direcaoAfastamento.x,
                limites.min.x + margemLimiteCampo, limites.max.x - margemLimiteCampo);
            float limiteZ = DistanciaAteLimite(gol.position.z, direcaoAfastamento.z,
                limites.min.z + margemLimiteCampo, limites.max.z - margemLimiteCampo);
            distanciaMaxima = Mathf.Min(distanciaMaxima, Mathf.Min(limiteX, limiteZ));
        }

        distanciaMaxima = Mathf.Max(0f, distanciaMaxima);
        float distanciaMinima = Mathf.Min(distanciaMinimaBatedorGol, distanciaMaxima);
        float distanciaBatedorGol = Random.Range(distanciaMinima, distanciaMaxima);
        float distanciaBolaGol = Mathf.Max(0f, distanciaBatedorGol - distanciaJogadorBola);

        Vector3 posicaoBola = gol.position + direcaoAfastamento * distanciaBolaGol;
        posicaoBola.y = bola.transform.position.y;
        bola.DefinirPosicaoInicial(posicaoBola);

        if (barreira != null)
        {
            BarreiraMovel movimento = barreira.GetComponent<BarreiraMovel>();
            if (movimento != null)
                movimento.PrepararCobranca(posicaoBola);
        }

        if (jogador != null)
        {
            Vector3 posicaoJogador = gol.position + direcaoAfastamento * distanciaBatedorGol;
            posicaoJogador.y = jogador.position.y;
            jogador.SetPositionAndRotation(posicaoJogador, Quaternion.LookRotation(direcaoGol, Vector3.up));
        }
    }

    private static float DistanciaAteLimite(float origem, float direcao, float minimo, float maximo)
    {
        if (direcao > 0.0001f) return (maximo - origem) / direcao;
        if (direcao < -0.0001f) return (minimo - origem) / direcao;
        return float.PositiveInfinity;
    }

    // ---------- Chute ----------
    private void Chutar()
    {
        estado = EstadoJogo.BolaEmJogo;
        if (barraForca != null) barraForca.DefinirVisibilidade(false);
        float imprecisao = indicadorPrecisao != null ? indicadorPrecisao.ImprecisaoAtual : 0f;
        if (indicadorPrecisao != null) indicadorPrecisao.DefinirVisibilidade(false);
        mensagemTexto.gameObject.SetActive(false);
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
        bool chuteForte = false;
        if (temPowerUp)
        {
            switch (powerUpAtual)
            {
                case TipoPowerUp.ChuteForte:
                    velocidade *= multiplicadorForte;
                    chuteForte = true;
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

        float multiplicadorFinal = multiplicadorForcaSelecionado;
        if (barraForca != null && Random.value < chancePuloDaForcaNoChute)
            multiplicadorFinal = barraForca.PularNoChute();
        velocidade *= multiplicadorFinal;

        if (miraAssistida)
        {
            alvo.x = Mathf.Clamp(alvo.x, -3.2f, 3.2f);
            alvo.y = Mathf.Clamp(alvo.y, 0.35f, 2.05f);
            miraAssistida = false;
        }

        // Aura aberta: escolhe aleatoriamente um desvio lateral; a força fica travada.
        if (indicadorPrecisao != null)
        {
            float magnitude = Random.Range(0f, desvioMaximoHorizontalPrecisao) * imprecisao;
            if (chuteForte)
                magnitude += Random.Range(0f, desvioAdicionalChuteForte);

            if (magnitude > 0f)
            {
                Vector3 direcaoGol = Vector3.ProjectOnPlane(gol.position - origem, Vector3.up).normalized;
                Vector3 lateral = Vector3.Cross(Vector3.up, direcaoGol).normalized;
                float lado = Random.value < 0.5f ? -1f : 1f;
                alvo += lateral * magnitude * lado;
            }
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

        Vector3 velocidadeChute = (mira - origem).normalized * velocidade;
        Vector3 direcaoGolHorizontal = Vector3.ProjectOnPlane(gol.position - origem, Vector3.up).normalized;
        float velocidadeEmDirecaoGol = Vector3.Dot(Vector3.ProjectOnPlane(velocidadeChute, Vector3.up), direcaoGolHorizontal);
        float distanciaAtePlanoGol = Vector3.Dot(Vector3.ProjectOnPlane(gol.position - origem, Vector3.up), direcaoGolHorizontal);
        float tempoAteGol = velocidadeEmDirecaoGol > 0.01f ? distanciaAtePlanoGol / velocidadeEmDirecaoGol : tempo;
        float antecedencia = Mathf.Min(antecedenciaMergulhoGoleiro, tempoAteGol * 0.5f);

        bola.Chutar(velocidadeChute, curva, chuteForte);
        goleiro.AgendarMergulho(alvo, Mathf.Max(0f, tempoAteGol - antecedencia));
        AtualizarPlacar();
        StartCoroutine(AcompanharJogada());
    }

    private IEnumerator AcompanharJogada()
    {
        float limite = Time.time + tempoMaxBola;
        while (!resultadoDefinido && Time.time < limite)
            yield return null;

        if (!resultadoDefinido) Resolver("Pra fora!");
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

    public void RegistrarBarreira(bool superChute, Vector3 pontoImpacto)
    {
        if (!superChute)
        {
            Resolver("Bateu na barreira!");
            return;
        }

        if (!Resolver("SUPERCHUTE! A barreira explodiu!"))
            return;

        if (barreira != null)
        {
            barreira.SetActive(false);
            barreiraDesativada = true;
        }

        if (vfxExplosaoBarreira == null)
            return;

        GameObject explosao = Instantiate(vfxExplosaoBarreira, pontoImpacto, Quaternion.identity);
        ParticleSystem[] particulas = explosao.GetComponentsInChildren<ParticleSystem>();
        for (int i = 0; i < particulas.Length; i++)
        {
            ParticleSystem.MainModule modulo = particulas[i].main;
            modulo.startColor = new Color(1f, 0.42f, 0.08f, 1f);
        }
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
