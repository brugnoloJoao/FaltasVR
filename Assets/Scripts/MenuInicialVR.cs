using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Menu VR com início rápido e seleção de modelos para goleiro e barreira.</summary>
public class MenuInicialVR : MonoBehaviour
{
    public static MenuInicialVR Instancia { get; private set; }

    [Header("Ancoragem e tamanho no visor")]
    [SerializeField] private Vector2 ancoraViewport = new Vector2(0.5f, 0.5f);
    [SerializeField] private Vector2 deslocamentoViewport = Vector2.zero;
    [SerializeField, Min(0.5f)] private float distanciaDaCamera = 2.2f;
    [SerializeField, Range(0.4f, 0.9f)] private float fracaoAlturaTela = 0.72f;
    [SerializeField, Range(0.6f, 0.95f)] private float fracaoLarguraTela = 0.9f;

    private enum AcaoBotao { Iniciar, AbrirCustomizacao, Voltar, AlternarBarreira, AlternarGoleiro, IniciarCustomizado }
    private sealed class BotaoMenu
    {
        public AcaoBotao acao;
        public BoxCollider colisor;
        public Image fundo;
        public TextMeshProUGUI texto;
        public RectTransform retangulo;
        public float larguraMaxima;
        public Color corBase;
    }

    private readonly List<BotaoMenu> botoes = new List<BotaoMenu>();
    private readonly Vector3[] cantosFrustum = new Vector3[4];
    private GameObject painel;
    private GameObject paginaInicial;
    private GameObject paginaCustomizacao;
    private Camera cameraMenu;
    private RectTransform canvasRect;
    private RectTransform cartaoInicial;
    private RectTransform cartaoCustomizacao;
    private readonly List<RectTransform> titulos = new List<RectTransform>();
    private BotaoMenu botaoBarreira;
    private BotaoMenu botaoGoleiro;
    private bool usarModeloBarreira = true;
    private bool usarModeloGoleiro = true;
    private bool visivel;

    private void Awake()
    {
        Instancia = this;
        cameraMenu = GetComponent<Camera>();
        CriarMenu();
        AjustarAoDispositivo();
        Transform jogador = transform.root;
        Vector3 deslocamentoViewportMundo = painel.transform.localPosition;
        Vector3 frenteJogador = Vector3.ProjectOnPlane(jogador.forward, Vector3.up).normalized;
        if (frenteJogador.sqrMagnitude < 0.0001f)
            frenteJogador = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        float alturaOlhos = transform.position.y - jogador.position.y;
        Vector3 posicaoNoMundo = jogador.position
            + Vector3.up * alturaOlhos
            + frenteJogador * distanciaDaCamera
            + jogador.right * deslocamentoViewportMundo.x
            + Vector3.up * deslocamentoViewportMundo.y;
        Quaternion rotacaoNoMundo = Quaternion.LookRotation(frenteJogador, Vector3.up);

        // O menu fica à frente do corpo do jogador e continua parado quando ele vira a cabeça.
        painel.transform.SetParent(null, true);
        painel.transform.SetPositionAndRotation(posicaoNoMundo, rotacaoNoMundo);
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }

    private void Update()
    {
        if (!visivel || painel == null || !painel.activeInHierarchy)
            return;

        int camadaBotao = LayerMask.NameToLayer("Interactive");
        int mascara = camadaBotao >= 0 ? 1 << camadaBotao : Physics.DefaultRaycastLayers;
        bool temSelecao = Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 5f,
            mascara, QueryTriggerInteraction.Collide);
        for (int i = 0; i < botoes.Count; i++)
        {
            BotaoMenu botao = botoes[i];
            if (botao.colisor == null)
                continue;
            bool selecionado = temSelecao && hit.collider == botao.colisor && botao.colisor.gameObject.activeInHierarchy;
            botao.fundo.color = selecionado
                ? new Color(0.24f, 0.91f, 0.65f, 1f)
                : botao.corBase;
        }
    }

    public void DefinirVisibilidade(bool mostrar)
    {
        visivel = mostrar;
        if (painel != null)
            painel.SetActive(mostrar);
    }

    public bool ManipularSelecao(Collider alvo)
    {
        if (!visivel || alvo == null)
            return false;

        for (int i = 0; i < botoes.Count; i++)
        {
            BotaoMenu botao = botoes[i];
            if (botao.colisor != alvo || !botao.colisor.gameObject.activeInHierarchy)
                continue;

            switch (botao.acao)
            {
                case AcaoBotao.Iniciar:
                    FaltaManager.Instance.IniciarJogo();
                    break;
                case AcaoBotao.AbrirCustomizacao:
                    paginaInicial.SetActive(false);
                    paginaCustomizacao.SetActive(true);
                    AtualizarOpcoesCustomizacao();
                    break;
                case AcaoBotao.Voltar:
                    paginaCustomizacao.SetActive(false);
                    paginaInicial.SetActive(true);
                    break;
                case AcaoBotao.AlternarBarreira:
                    usarModeloBarreira = !usarModeloBarreira;
                    AtualizarOpcoesCustomizacao();
                    break;
                case AcaoBotao.AlternarGoleiro:
                    usarModeloGoleiro = !usarModeloGoleiro;
                    AtualizarOpcoesCustomizacao();
                    break;
                case AcaoBotao.IniciarCustomizado:
                    FaltaManager.Instance.IniciarJogo(usarModeloBarreira, usarModeloGoleiro);
                    break;
            }
            return true;
        }

        return false;
    }

    private void CriarMenu()
    {
        painel = new GameObject("Menu Inicial VR", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        painel.transform.SetParent(transform, false);
        canvasRect = painel.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(760f, 500f);
        Canvas canvas = painel.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 30;
        painel.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;

        paginaInicial = CriarPagina("Pagina Inicial", "FALTAS VR", out cartaoInicial);
        CriarBotao(paginaInicial.transform, "▶   COMEÇAR A JOGAR", AcaoBotao.Iniciar, new Vector2(0f, 5f), 440f, 86f);
        CriarBotao(paginaInicial.transform, "PERSONALIZAR PARTIDA", AcaoBotao.AbrirCustomizacao, new Vector2(0f, -98f), 440f, 76f);

        paginaCustomizacao = CriarPagina("Pagina Customizacao", "CUSTOMIZÁVEL", out cartaoCustomizacao);
        botaoBarreira = CriarBotao(paginaCustomizacao.transform, "", AcaoBotao.AlternarBarreira, new Vector2(0f, 35f), 580f, 82f);
        botaoGoleiro = CriarBotao(paginaCustomizacao.transform, "", AcaoBotao.AlternarGoleiro, new Vector2(0f, -62f), 580f, 82f);
        CriarBotao(paginaCustomizacao.transform, "VOLTAR", AcaoBotao.Voltar, new Vector2(-150f, -150f), 260f, 82f);
        CriarBotao(paginaCustomizacao.transform, "JOGAR", AcaoBotao.IniciarCustomizado, new Vector2(150f, -150f), 260f, 82f);
        AtualizarOpcoesCustomizacao();
        paginaInicial.SetActive(true);
        paginaCustomizacao.SetActive(false);
        painel.SetActive(false);
    }

    private GameObject CriarPagina(string nome, string titulo, out RectTransform cartao)
    {
        GameObject pagina = new GameObject(nome, typeof(RectTransform));
        pagina.transform.SetParent(canvasRect, false);
        RectTransform paginaRect = pagina.GetComponent<RectTransform>();
        paginaRect.anchorMin = Vector2.zero;
        paginaRect.anchorMax = Vector2.one;
        paginaRect.offsetMin = paginaRect.offsetMax = Vector2.zero;

        CriarImagem("Moldura " + nome, pagina.transform, Vector2.zero,
            new Vector2(712f, 452f), new Color(0.17f, 0.82f, 0.59f, 0.9f));
        cartao = CriarImagem("Cartao " + nome, pagina.transform, Vector2.zero,
            new Vector2(700f, 440f), new Color(0.018f, 0.035f, 0.055f, 0.98f)).rectTransform;
        CriarImagem("Destaque " + nome, pagina.transform, new Vector2(0f, 198f),
            new Vector2(120f, 5f), new Color(0.20f, 0.92f, 0.66f, 1f));
        CriarTexto("Kicker " + nome, pagina.transform, "TREINE • AJUSTE • MARQUE",
            new Vector2(0f, 172f), new Vector2(600f, 30f), 18f).color = new Color(0.47f, 0.77f, 0.72f);
        TextMeshProUGUI label = CriarTexto("Titulo " + nome, pagina.transform, titulo,
            new Vector2(0f, 112f), new Vector2(620f, 82f), 58f);
        titulos.Add(label.rectTransform);
        return pagina;
    }

    private BotaoMenu CriarBotao(Transform pai, string texto, AcaoBotao acao, Vector2 posicao, float largura, float altura)
    {
        GameObject objeto = new GameObject("Botao " + acao, typeof(RectTransform), typeof(Image), typeof(BoxCollider));
        objeto.transform.SetParent(pai, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        ConfigurarRetangulo(rect, posicao, new Vector2(largura, altura));
        Image imagem = objeto.GetComponent<Image>();
        Color corBase = acao == AcaoBotao.Iniciar || acao == AcaoBotao.IniciarCustomizado
            ? new Color(0.08f, 0.58f, 0.39f, 1f)
            : new Color(0.10f, 0.16f, 0.21f, 1f);
        imagem.color = corBase;
        imagem.raycastTarget = false;
        BoxCollider colisor = objeto.GetComponent<BoxCollider>();
        colisor.size = new Vector3(largura, altura, 20f);
        int camadaInterativa = LayerMask.NameToLayer("Interactive");
        if (camadaInterativa >= 0)
            objeto.layer = camadaInterativa;

        TextMeshProUGUI label = CriarTexto("Texto", rect, texto, Vector2.zero,
            new Vector2(largura * 0.94f, altura * 0.88f), 34f);
        BotaoMenu botao = new BotaoMenu
        {
            acao = acao,
            colisor = colisor,
            fundo = imagem,
            texto = label,
            retangulo = rect,
            larguraMaxima = largura,
            corBase = corBase
        };
        botoes.Add(botao);
        return botao;
    }

    private void AtualizarOpcoesCustomizacao()
    {
        if (botaoBarreira != null)
            botaoBarreira.texto.text = usarModeloBarreira
                ? "BARREIRA: FOOTBALL ESSENTIALS 3D"
                : "BARREIRA: OCULTA";
        if (botaoGoleiro != null)
            botaoGoleiro.texto.text = usarModeloGoleiro
                ? "GOLEIRO: FOOTBALL ESSENTIALS 3D"
                : "GOLEIRO: OCULTO";
    }

    private void AjustarAoDispositivo()
    {
        if (cameraMenu == null || painel == null || canvasRect == null)
            return;

        float distancia = Mathf.Max(0.5f, distanciaDaCamera);
        Camera.MonoOrStereoscopicEye olho = cameraMenu.stereoEnabled
            ? Camera.MonoOrStereoscopicEye.Left
            : Camera.MonoOrStereoscopicEye.Mono;
        cameraMenu.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), distancia, olho, cantosFrustum);
        float larguraVisivel = Mathf.Abs(cantosFrustum[2].x - cantosFrustum[0].x);
        float alturaVisivel = Mathf.Abs(cantosFrustum[2].y - cantosFrustum[0].y);
        if (larguraVisivel <= 0.001f || alturaVisivel <= 0.001f)
        {
            alturaVisivel = 2f * distancia * Mathf.Tan(cameraMenu.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float aspecto = cameraMenu.aspect > 0.01f ? cameraMenu.aspect : (float)Screen.width / Mathf.Max(1, Screen.height);
            larguraVisivel = alturaVisivel * aspecto;
        }

        float escala = alturaVisivel * fracaoAlturaTela / 500f;
        float larguraCanvas = larguraVisivel * fracaoLarguraTela / Mathf.Max(0.0001f, escala);
        if (Mathf.Abs(canvasRect.sizeDelta.x - larguraCanvas) > 0.05f)
        {
            canvasRect.sizeDelta = new Vector2(larguraCanvas, 500f);
            cartaoInicial.sizeDelta = new Vector2(larguraCanvas * 0.92f, 440f);
            cartaoCustomizacao.sizeDelta = new Vector2(larguraCanvas * 0.92f, 440f);
            for (int i = 0; i < titulos.Count; i++)
                titulos[i].sizeDelta = new Vector2(larguraCanvas * 0.9f, 82f);
            for (int i = 0; i < botoes.Count; i++)
            {
                BotaoMenu botao = botoes[i];
                float largura = Mathf.Min(botao.larguraMaxima, larguraCanvas * 0.82f);
                botao.retangulo.sizeDelta = new Vector2(largura, botao.retangulo.sizeDelta.y);
                botao.colisor.size = new Vector3(largura, botao.retangulo.sizeDelta.y, 20f);
                botao.texto.rectTransform.sizeDelta = new Vector2(largura * 0.94f, botao.retangulo.sizeDelta.y * 0.88f);
            }
        }

        Vector2 ancora = new Vector2(Mathf.Clamp01(ancoraViewport.x), Mathf.Clamp01(ancoraViewport.y));
        Vector2 posicaoViewport = ancora - new Vector2(0.5f, 0.5f) + deslocamentoViewport;
        Vector3 posicao = new Vector3(posicaoViewport.x * larguraVisivel, posicaoViewport.y * alturaVisivel, distancia);
        if ((painel.transform.localPosition - posicao).sqrMagnitude > 0.000001f)
            painel.transform.localPosition = posicao;
        if (Mathf.Abs(painel.transform.localScale.x - escala) > 0.000001f)
            painel.transform.localScale = Vector3.one * escala;
    }

    private static Image CriarImagem(string nome, Transform pai, Vector2 posicao, Vector2 tamanho, Color cor)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(Image));
        objeto.transform.SetParent(pai, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        ConfigurarRetangulo(rect, posicao, tamanho);
        Image imagem = objeto.GetComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = false;
        return imagem;
    }

    private static TextMeshProUGUI CriarTexto(string nome, Transform pai, string texto, Vector2 posicao, Vector2 tamanho, float fonte)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        objeto.transform.SetParent(pai, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        ConfigurarRetangulo(rect, posicao, tamanho);
        TextMeshProUGUI label = objeto.GetComponent<TextMeshProUGUI>();
        label.font = TMP_Settings.defaultFontAsset;
        label.text = texto;
        label.fontSize = fonte;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18f;
        label.fontSizeMax = fonte;
        return label;
    }

    private static void ConfigurarRetangulo(RectTransform rect, Vector2 posicao, Vector2 tamanho)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
    }
}
