using UnityEngine;

public enum TipoPowerUp
{
    ChuteForte,
    Efeito,
    GoleiroLento,
    GolDuplo,
    BarreiraSome,
    MiraAssistida
}

public class PowerUp : MonoBehaviour
{
    public TipoPowerUp tipo;
    public GameObject particulas;

    [SerializeField] private float rotacao = 90f;
    [SerializeField] private float flutuacao = 0.15f;
    [SerializeField] private float velFlutuacao = 2f;

    private Vector3 inicio;
    private bool coletado;

    private void Start()
    {
        inicio = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotacao * Time.deltaTime, Space.World);
        float y = inicio.y + Mathf.Sin(Time.time * velFlutuacao) * flutuacao;
        transform.position = new Vector3(inicio.x, y, inicio.z);
    }

    public void Coletar()
    {
        if (coletado) return;
        if (!FaltaManager.Instance.ReceberPowerUp(tipo)) return;

        coletado = true;
        if (particulas != null)
            Instantiate(particulas, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
