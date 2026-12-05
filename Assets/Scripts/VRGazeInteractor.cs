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

    private void Awake()
    {
        vrCamera = GetComponent<Camera>();
    }

    private void Update()
    {
        bool clicked = Api.IsTriggerPressed;
#if UNITY_EDITOR
        clicked |= Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#endif
        if (!clicked) return;

        Ray ray = new Ray(vrCamera.transform.position, vrCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance,
                interactiveLayers, QueryTriggerInteraction.Collide))
        {
            PowerUp pu = hit.collider.GetComponentInParent<PowerUp>();
            if (pu != null)
            {
                pu.Coletar();
                return;
            }

            VRTeleportPoint ponto = hit.collider.GetComponentInParent<VRTeleportPoint>();
            if (ponto != null)
            {
                ponto.Teleport();
                return;
            }
        }

        FaltaManager.Instance.AoClicarNoVazio();
    }
}
