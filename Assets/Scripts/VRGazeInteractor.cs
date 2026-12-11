using UnityEngine;
using Google.XR.Cardboard;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Camera))]
public class VRGazeInteractor : MonoBehaviour
{
    [SerializeField] private float maxDistance = 30f;
    [SerializeField] private LayerMask interactiveLayers;

    private Camera vrCamera;
    private bool triggerAnterior;

    private void Awake()
    {
        vrCamera = GetComponent<Camera>();
    }

    private void Update()
    {
        bool triggerPressionado = Api.IsTriggerPressed;
        bool clicked = triggerPressionado && !triggerAnterior;
        triggerAnterior = triggerPressionado;
#if UNITY_EDITOR
        clicked |= Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#endif
        if (!clicked) return;

        Ray ray = new Ray(vrCamera.transform.position, vrCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance,
                interactiveLayers, QueryTriggerInteraction.Collide))
        {
            MenuInicialVR menu = MenuInicialVR.Instancia;
            if (menu != null && menu.ManipularSelecao(hit.collider))
            {
                return;
            }

            PowerUp pu = hit.collider.GetComponentInParent<PowerUp>();
            if (pu != null && FaltaManager.Instance.PodeColetarPowerUps)
            {
                pu.Coletar();
                return;
            }
        }

        FaltaManager.Instance.AoClicarNoVazio();
    }
}
