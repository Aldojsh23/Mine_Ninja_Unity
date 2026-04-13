using UnityEngine;
using TMPro;

public class Rock : MonoBehaviour
{
    [Header("Visual")]
    public SpriteRenderer spriteRenderer;
    public TextMeshPro hitsLabel;

    // Estos valores se asignan UNA sola vez y nunca cambian
    private MineralType _mineralType;
    private int _hitsRequired;
    private int _currentHits;
    private bool _initialized = false;
    private bool _destroyed = false;
    private RockAudio _rockAudio;

    // Propiedades de solo lectura para acceso externo
    public MineralType mineralType => _mineralType;
    public int hitsRequired => _hitsRequired;
    public int currentHits => _currentHits;
    public bool IsDestroyed => _destroyed;

    void Awake()
    {
        // Detecta si hay mas de un componente Rock en este objeto
        Rock[] rocks = GetComponents<Rock>();
        if (rocks.Length > 1)
        {
            Debug.LogError("ERROR: El prefab tiene " + rocks.Length +
                           " componentes Rock. Elimina los duplicados.");
            // Auto-destruye los duplicados
            for (int i = 1; i < rocks.Length; i++)
            {
                Destroy(rocks[i]);
            }
        }

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (hitsLabel == null)
            hitsLabel = GetComponentInChildren<TextMeshPro>();

        _rockAudio = GetComponent<RockAudio>();
        Initialize();

        gameObject.name = "Rock_" + _mineralType + "_" + GetInstanceID();
    }

    void Initialize()
    {
        // Guarda si ya fue inicializada, nunca se vuelve a llamar
        if (_initialized) return;
        _initialized = true;

        // Elige mineral aleatorio
        int rand = Random.Range(0, 6);
        _mineralType = (MineralType)rand;

        // Asigna golpes requeridos segun mineral
        switch (_mineralType)
        {
            case MineralType.Carbon: _hitsRequired = 1; break;
            case MineralType.Cobre: _hitsRequired = 2; break;
            case MineralType.Hierro: _hitsRequired = 3; break;
            case MineralType.Oro: _hitsRequired = 4; break;
            case MineralType.Diamante: _hitsRequired = 5; break;
            case MineralType.Cristal: _hitsRequired = 6; break;
            default: _hitsRequired = 1; break;
        }

        // Golpes actuales siempre arrancan en 0
        _currentHits = 0;

        // Asigna color segun mineral, nunca cambia despues
        Color color = Color.white;
        switch (_mineralType)
        {
            case MineralType.Carbon: color = new Color(0.2f, 0.2f, 0.2f); break;
            case MineralType.Cobre: color = new Color(0.8f, 0.4f, 0.1f); break;
            case MineralType.Hierro: color = new Color(0.6f, 0.6f, 0.6f); break;
            case MineralType.Oro: color = new Color(1f, 0.8f, 0.0f); break;
            case MineralType.Diamante: color = new Color(0.4f, 0.9f, 1f); break;
            case MineralType.Cristal: color = new Color(0.7f, 0.3f, 1f); break;
        }
        spriteRenderer.color = color;

        // Muestra el numero inicial
        UpdateLabel();

        Debug.Log("Roca creada: " + _mineralType +
                  " | Golpes necesarios: " + _hitsRequired);
    }

    void UpdateLabel()
    {
        int hitsLeft = _hitsRequired - _currentHits;
        if (hitsLabel != null)
            hitsLabel.text = hitsLeft.ToString();
    }

    public void ReceiveHit()
    {
        if (_destroyed) return;

        _currentHits++;
        int hitsLeft = _hitsRequired - _currentHits;

        UpdateLabel();

        if (_currentHits >= _hitsRequired)
        {
            _destroyed = true;

            // Reproduce el sonido en un objeto independiente antes de destruir
            if (_rockAudio != null && _rockAudio.rotaSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    _rockAudio.rotaSound,
                    transform.position,
                    1f
                );
            }

            if (GameManager.Instance != null)
                GameManager.Instance.AddScore(_mineralType);

            Destroy(gameObject);
        }
        else
        {
            if (_rockAudio != null)
                _rockAudio.PlayGolpe();
        }
    }
}

public enum MineralType
{
    Carbon,
    Cobre,
    Hierro,
    Oro,
    Diamante,
    Cristal
}