using UnityEngine;

/// <summary>Completa o gol simples da cena com uma rede quadriculada e apoios visuais.</summary>
public class GolVisual : MonoBehaviour
{
    private const float Largura = 7.32f;
    private const float Altura = 2.44f;
    private const float Profundidade = 2f;

    private void Awake()
    {
        Transform fundo = transform.Find("RedeFundo");
        if (fundo != null)
        {
            Renderer painelOpaco = fundo.GetComponent<Renderer>();
            if (painelOpaco != null) painelOpaco.enabled = false;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;

        Material materialRede = CriarMaterial(shader, new Color(0.78f, 0.9f, 0.86f));
        Material materialApoio = CriarMaterial(shader, new Color(0.06f, 0.18f, 0.16f));
        CriarRedeDeFundo(materialRede);
        CriarLaterais(materialRede);
        CriarTeto(materialRede);
        CriarApoios(materialApoio);
    }

    private void CriarRedeDeFundo(Material material)
    {
        const float z = Profundidade + 0.08f;
        for (int i = 0; i <= 12; i++)
        {
            float x = Mathf.Lerp(-Largura * 0.48f, Largura * 0.48f, i / 12f);
            CriarBarra("Fio vertical " + i, new Vector3(x, Altura * 0.5f, z),
                new Vector3(0.018f, Altura, 0.018f), material);
        }

        for (int i = 0; i <= 6; i++)
        {
            float y = Mathf.Lerp(0.06f, Altura - 0.06f, i / 6f);
            CriarBarra("Fio horizontal " + i, new Vector3(0f, y, z),
                new Vector3(Largura, 0.018f, 0.018f), material);
        }
    }

    private void CriarLaterais(Material material)
    {
        for (int lado = -1; lado <= 1; lado += 2)
        {
            float x = lado * (Largura * 0.5f - 0.015f);
            for (int i = 0; i <= 4; i++)
            {
                float z = Mathf.Lerp(0.08f, Profundidade, i / 4f);
                CriarBarra("Fio lateral vertical", new Vector3(x, Altura * 0.5f, z),
                    new Vector3(0.018f, Altura, 0.018f), material);
            }

            for (int i = 0; i <= 5; i++)
            {
                float y = Mathf.Lerp(0.06f, Altura - 0.06f, i / 5f);
                CriarBarra("Fio lateral horizontal", new Vector3(x, y, Profundidade * 0.5f),
                    new Vector3(0.018f, 0.018f, Profundidade), material);
            }
        }
    }

    private void CriarTeto(Material material)
    {
        for (int i = 0; i <= 8; i++)
        {
            float x = Mathf.Lerp(-Largura * 0.48f, Largura * 0.48f, i / 8f);
            CriarBarra("Fio do teto", new Vector3(x, Altura - 0.015f, Profundidade * 0.5f),
                new Vector3(0.018f, 0.018f, Profundidade), material);
        }

        for (int i = 0; i <= 3; i++)
        {
            float z = Mathf.Lerp(0.08f, Profundidade, i / 3f);
            CriarBarra("Fio transversal do teto", new Vector3(0f, Altura - 0.015f, z),
                new Vector3(Largura, 0.018f, 0.018f), material);
        }
    }

    private void CriarApoios(Material material)
    {
        for (int lado = -1; lado <= 1; lado += 2)
        {
            float x = lado * (Largura * 0.5f + 0.12f);
            CriarBarra("Base de apoio", new Vector3(x, 0.035f, 0.28f),
                new Vector3(0.36f, 0.07f, 0.58f), material);
            CriarBarra("Haste traseira", new Vector3(x, Altura * 0.5f, Profundidade),
                new Vector3(0.07f, Altura, 0.07f), material);
        }

        CriarBarra("Travessa traseira", new Vector3(0f, Altura, Profundidade),
            new Vector3(Largura + 0.14f, 0.07f, 0.07f), material);
    }

    private Material CriarMaterial(Shader shader, Color cor)
    {
        Material material = new Material(shader) { color = cor };
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.22f);
        return material;
    }

    private void CriarBarra(string nome, Vector3 posicao, Vector3 escala, Material material)
    {
        GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barra.name = nome;
        barra.transform.SetParent(transform, false);
        barra.transform.localPosition = posicao;
        barra.transform.localScale = escala;
        barra.GetComponent<BoxCollider>().enabled = false;
        barra.GetComponent<Renderer>().sharedMaterial = material;
    }
}
