using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class SlashDetector : MonoBehaviour
{
    [Header("Effects")]
    public GameObject hitParticlePrefab;

    private Camera mainCamera;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Mobile
        if (Touch.activeTouches.Count > 0)
        {
            foreach (var touch in Touch.activeTouches)
            {
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    TryHitAtScreenPos(touch.screenPosition);
                }
            }
        }

        // Editor
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryHitAtScreenPos(Mouse.current.position.ReadValue());
        }
    }

    void TryHitAtScreenPos(Vector2 screenPos)
    {
        Ray ray = mainCamera.ScreenPointToRay(
            new Vector3(screenPos.x, screenPos.y, 0f)
        );

        // Detecta TODOS los colliders en ese rayo
        RaycastHit2D[] hits = Physics2D.RaycastAll(ray.origin, ray.direction);

        if (hits.Length == 0)
        {
            Debug.Log("Raycast no golpeo nada");
            return;
        }

        // Busca la roca que esta mas cerca de la camara (Z mas alto = mas visible)
        Rock closestRock = null;
        float highestZ = float.MinValue;

        foreach (RaycastHit2D hit in hits)
        {
            Rock rock = hit.collider.GetComponent<Rock>();
            if (rock != null)
            {
                float z = hit.collider.transform.position.z;
                if (z > highestZ)
                {
                    highestZ = z;
                    closestRock = rock;
                }
            }
        }

        if (closestRock != null)
        {
            Debug.Log("Golpeando: " + closestRock.gameObject.name);
            closestRock.ReceiveHit();
            SpawnHitEffect(hits[0].point);
        }
    }

    void SpawnHitEffect(Vector2 pos)
    {
        if (hitParticlePrefab == null) return;
        GameObject effect = Instantiate(hitParticlePrefab, pos, Quaternion.identity);
        ParticleSystem ps = effect.GetComponent<ParticleSystem>();
        if (ps != null) ps.Play();
        Destroy(effect, 1f);
    }
}