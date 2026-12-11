using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Barra oscilante presa à câmera, com força mínima nas pontas e máxima no centro.</summary>
public class BarraForcaVR : MonoBehaviour
{
    [Header("Ajuste da força")]
    [SerializeField, Min(0f)] private float velocidadeOscilacao = 2f;
    [SerializeField, Range(0f, 1f)] private float forcaMinima = 0.35f;
    [SerializeField, Range(0f, 1f)] private float forcaMaxima = 1f;
    [SerializeField, Min(0.01f)] private float duracaoVisualPulo = 0.18f;

    [Header("Posição no visor VR")]
    [SerializeField] private Vector3 posicaoLocal = new Vector3(0f, -0.24f, 0.8f);
    [SerializeField, Min(0.0001f)] private float escalaMundo = 0.0015f;

    private RectTransform marcador;
    private GameObject painel;
    private Texture2D texturaMapaCalor;
    private Sprite spriteMapaCalor;
    private float progresso;
    private bool visivel;
    private bool puloAtivo;
    private float posicaoPulo;
    private float fimPulo;

    public float MultiplicadorAtual => Mathf.Lerp(forcaMinima, forcaMaxima, progresso);

    private void Awake()
    {
        CriarInterface();
    }

    private void Update()
    {
        float posicao = Mathf.PingPong(Time.time * velocidadeOscilacao, 1f);
        if (puloAtivo)
        {
            if (Time.time >= fimPulo)
            {
                puloAtivo = false;
                visivel = false;
            }
            else
            {
                posicao = posicaoPulo;
            }
        }

        progresso = 1f - Mathf.Abs(2f * posicao - 1f);

        if (painel != null && painel.activeSelf != visivel)
            painel.SetActive(visivel);

        if (marcador != null)
            marcador.anchoredPosition = new Vector2(Mathf.Lerp(-285f, 285f, posicao), 0f);
    }

    public float PularNoChute()
    {
        posicaoPulo = Random.value;
        progresso = 1f - Mathf.Abs(2f * posicaoPulo - 1f);
        puloAtivo = true;
        fimPulo = Time.time + duracaoVisualPulo;
        visivel = true;

        if (painel != null)
            painel.SetActive(true);
        if (marcador != null)
            marcador.anchoredPosition = new Vector2(Mathf.Lerp(-285f, 285f, posicaoPulo), 0f);

        return MultiplicadorAtual;
    }

    public void DefinirVisibilidade(bool mostrar)
    {
        visivel = mostrar;
        if (painel != null)
            painel.SetActive(mostrar);
    }

    private void CriarInterface()
    {
        painel = new GameObject("Barra de Forca VR", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        painel.transform.SetParent(transform, false);
        painel.transform.localPosition = posicaoLocal;
        painel.transform.localRotation = Quaternion.identity;
        painel.transform.localScale = Vector3.one * escalaMundo;

        Canvas canvas = painel.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 20;

        RectTransform canvasRect = painel.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(640f, 125f);

        CanvasScaler scaler = painel.GetComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;

        Image fundo = CriarImagem("Fundo", canvasRect, Vector2.zero, new Vector2(620f, 115f), new Color(0.025f, 0.055f, 0.08f, 0.94f));
        fundo.raycastTarget = false;

        CriarTexto("Titulo", canvasRect, "FORÇA DO CHUTE", new Vector2(0f, 34f), new Vector2(580f, 30f), 25f, TextAlignmentOptions.Center, Color.white);

        Image mapaCalor = CriarImagem("Mapa de calor", canvasRect, new Vector2(0f, -18f), new Vector2(580f, 36f), Color.white);
        spriteMapaCalor = CriarSpriteMapaCalor(out texturaMapaCalor);
        mapaCalor.sprite = spriteMapaCalor;
        mapaCalor.type = Image.Type.Simple;
        mapaCalor.preserveAspect = false;
        RectTransform trilho = mapaCalor.rectTransform;

        marcador = CriarRetangulo("Contorno do indicador", trilho, new Vector2(-285f, 0f), new Vector2(14f, 54f), new Color(0.02f, 0.025f, 0.035f, 1f));
        CriarRetangulo("Indicador", marcador, Vector2.zero, new Vector2(7f, 45f), Color.white);

        painel.SetActive(visivel);
    }

    private static RectTransform CriarRetangulo(string nome, Transform pai, Vector2 posicao, Vector2 tamanho, Color cor)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(Image));
        objeto.transform.SetParent(pai, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
        Image imagem = objeto.GetComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = false;
        return rect;
    }

    private static Image CriarImagem(string nome, Transform pai, Vector2 posicao, Vector2 tamanho, Color cor)
    {
        return CriarRetangulo(nome, pai, posicao, tamanho, cor).GetComponent<Image>();
    }

    private static Sprite CriarSpriteMapaCalor(out Texture2D textura)
    {
        const int largura = 256;
        const int altura = 8;
        textura = new Texture2D(largura, altura, TextureFormat.RGBA32, false)
        {
            name = "Textura runtime - Mapa de calor da força",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        Color fraco = new Color(0.04f, 0.38f, 1f, 1f);
        Color forte = new Color(1f, 0.14f, 0.025f, 1f);
        for (int x = 0; x < largura; x++)
        {
            float posicao = x / (float)(largura - 1);
            float calor = 1f - Mathf.Abs(2f * posicao - 1f);
            Color cor = Color.Lerp(fraco, forte, calor);
            for (int y = 0; y < altura; y++)
                textura.SetPixel(x, y, cor);
        }
        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, largura, altura), new Vector2(0.5f, 0.5f), 100f);
    }

    private void OnDestroy()
    {
        if (spriteMapaCalor != null) Destroy(spriteMapaCalor);
        if (texturaMapaCalor != null) Destroy(texturaMapaCalor);
    }

    private static void CriarTexto(string nome, Transform pai, string texto, Vector2 posicao, Vector2 tamanho, float fonte, TextAlignmentOptions alinhamento, Color cor)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        objeto.transform.SetParent(pai, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;

        TextMeshProUGUI label = objeto.GetComponent<TextMeshProUGUI>();
        label.font = TMP_Settings.defaultFontAsset;
        label.text = texto;
        label.fontSize = fonte;
        label.alignment = alinhamento;
        label.color = cor;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
    }
}
