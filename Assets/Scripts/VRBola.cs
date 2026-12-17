using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VRBola : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 posInicial;
    private Vector3 curva; // Aceleração lateral do power-up Efeito.
    private bool emJogo;
    private bool superChute;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        posInicial = transform.position;
    }

    public void Chutar(Vector3 velocidade, Vector3 aceleracaoCurva, bool chuteForte)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        curva = aceleracaoCurva;
        superChute = chuteForte;
        emJogo = true;
        rb.AddForce(velocidade, ForceMode.VelocityChange);
    }

    public void Resetar()
    {
        emJogo = false;
        curva = Vector3.zero;
        superChute = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = posInicial;
        transform.position = posInicial;
    }

    public void DefinirPosicaoInicial(Vector3 novaPosicao)
    {
        posInicial = novaPosicao;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = posInicial;
        transform.position = posInicial;
    }

    private void FixedUpdate()
    {
        if (emJogo && curva != Vector3.zero)
            rb.AddForce(curva, ForceMode.Acceleration);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (emJogo && other.CompareTag("Gol"))
            FaltaManager.Instance.RegistrarGol();
    }

    private void OnCollisionEnter(Collision c)
    {
        if (!emJogo) return;

        if (c.collider.CompareTag("Goleiro"))
            FaltaManager.Instance.RegistrarDefesa();
        else if (c.collider.CompareTag("Barreira"))
        {
            Vector3 pontoImpacto = c.contactCount > 0 ? c.GetContact(0).point : transform.position;
            FaltaManager.Instance.RegistrarBarreira(superChute, pontoImpacto);
        }

        curva = Vector3.zero; // Ao colidir, a curva termina.
    }
}
