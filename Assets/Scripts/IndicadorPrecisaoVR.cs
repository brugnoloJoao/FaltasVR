using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Aura pulsante ao redor da bola que representa a imprecisão do chute.</summary>
public class IndicadorPrecisaoVR : MonoBehaviour
{
    [Header("Oscilação da aura")]
    [SerializeField, Min(0.01f)] private float raioMinimo = 0.35f;
    [SerializeField, Min(0.02f)] private float raioMaximo = 0.9f;
    [SerializeField, Min(0f)] private float velocidadeOscilacao = 2.4f;

    [Header("Aparência")]
    [SerializeField, Range(16, 96)] private int segmentos = 48;
    [SerializeField, Min(0.005f)] private float espessura = 0.025f;

    private readonly LineRenderer[] aneis = new LineRenderer[3];
    private Material materialAura;
    private bool visivel;
    private float inicioOscilacao;

    /// <summary>0 representa precisão máxima; 1 representa precisão mínima.</summary>
    public float ImprecisaoAtual => Mathf.PingPong((Time.time - inicioOscilacao) * velocidadeOscilacao, 1f);

    private void Awake()
    {
        CriarAura();
    }

    private void Update()
    {
        float fase = ImprecisaoAtual;
        float raio = Mathf.Lerp(raioMinimo, Mathf.Max(raioMinimo + 0.01f, raioMaximo), fase);

        Color cor = Color.Lerp(new Color(0.2f, 1f, 0.65f, 0.95f), new Color(1f, 0.38f, 0.12f, 0.95f), fase);
        if (materialAura != null)
        {
            if (materialAura.HasProperty("_BaseColor")) materialAura.SetColor("_BaseColor", cor);
            if (materialAura.HasProperty("_Color")) materialAura.SetColor("_Color", cor);
        }

        for (int i = 0; i < aneis.Length; i++)
        {
            LineRenderer anel = aneis[i];
            if (anel == null) continue;

            anel.enabled = visivel;
            anel.startColor = cor;
            anel.endColor = cor;
            for (int ponto = 0; ponto < segmentos; ponto++)
            {
                float angulo = ponto * Mathf.PI * 2f / segmentos;
                anel.SetPosition(ponto, new Vector3(Mathf.Cos(angulo) * raio, Mathf.Sin(angulo) * raio, 0f));
            }
        }
    }

    public void DefinirVisibilidade(bool mostrar)
    {
        if (mostrar && !visivel)
            inicioOscilacao = Time.time;
        visivel = mostrar;
        foreach (LineRenderer anel in aneis)
            if (anel != null) anel.enabled = mostrar;
    }

    private void CriarAura()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogWarning("Não foi possível encontrar um shader para a aura de precisão.", this);
            return;
        }

        materialAura = new Material(shader) { name = "Material runtime - Aura de Precisão" };
        if (materialAura.HasProperty("_Surface"))
        {
            materialAura.SetFloat("_Surface", 1f);
            materialAura.SetFloat("_Blend", 0f);
            materialAura.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            materialAura.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            materialAura.SetFloat("_ZWrite", 0f);
            materialAura.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            materialAura.renderQueue = (int)RenderQueue.Transparent;
        }

        GameObject raizAura = new GameObject("Aura de Precisão");
        raizAura.transform.SetParent(transform, false);
        Vector3 escalaBola = transform.lossyScale;
        raizAura.transform.localScale = new Vector3(
            Mathf.Abs(escalaBola.x) > 0.0001f ? 1f / escalaBola.x : 1f,
            Mathf.Abs(escalaBola.y) > 0.0001f ? 1f / escalaBola.y : 1f,
            Mathf.Abs(escalaBola.z) > 0.0001f ? 1f / escalaBola.z : 1f);

        for (int i = 0; i < aneis.Length; i++)
        {
            GameObject objetoAnel = new GameObject($"Aura de Precisão - Anel {i + 1}");
            objetoAnel.transform.SetParent(raizAura.transform, false);
            if (i == 1) objetoAnel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            else if (i == 2) objetoAnel.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            LineRenderer anel = objetoAnel.AddComponent<LineRenderer>();
            anel.useWorldSpace = false;
            anel.loop = true;
            anel.positionCount = segmentos;
            anel.alignment = LineAlignment.TransformZ;
            anel.widthMultiplier = espessura;
            anel.numCapVertices = 4;
            anel.shadowCastingMode = ShadowCastingMode.Off;
            anel.receiveShadows = false;
            anel.sharedMaterial = materialAura;
            anel.enabled = false;
            aneis[i] = anel;
        }
    }

    private void OnDestroy()
    {
        if (materialAura != null)
            Destroy(materialAura);
    }
}
