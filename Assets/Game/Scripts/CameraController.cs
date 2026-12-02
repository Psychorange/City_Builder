using UnityEngine;
using UnityEngine.InputSystem;
// La caméra vue du ciel. Ce script va sur un objet "pivot" posé au sol (CameraRig) :
// on déplace et on tourne le pivot, et la caméra, son enfant, recule ou avance pour zoomer.
public class CameraController : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private Transform _cameraTransform;
    [Header("Déplacement")]
    [SerializeField] private float _moveSpeed = 12f;
    [Tooltip("Multiplicateur quand on tient Shift")]
    [SerializeField] private float _fastMultiplier = 2.5f;
    [SerializeField] private bool _useScreenEdges = false;
    [Tooltip("Épaisseur des bords de l'écran qui font bouger la caméra, en pixels")]
    [SerializeField] private float _edgeSize = 15f;
    
    [Header("Rotation")]
    [Tooltip("Degrés par seconde")]
    [SerializeField] private float _rotationSpeed = 90f;
    
    [Header("Zoom")]
    [SerializeField] private float _startZoom = 20f;
    [SerializeField] private float _minZoom = 3f;
    [SerializeField] private float _maxZoom = 40f;
    [Tooltip("Distance gagnée ou perdue à chaque cran de molette")]
    [SerializeField] private float _zoomStep = 2f;
    [SerializeField] private float _zoomSmoothness = 8f;
    [Tooltip("Inclinaison de la caméra vers le sol, en degrés")]
    [SerializeField] private float _pitch = 55f;
    
    private float _targetZoom;
    private float _currentZoom;
    private void Start()
    {
        _currentZoom = _startZoom;
        ApplyZoom();
    }
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null)
        {
            return;
        }
        // Le temps écoulé depuis l'image précédente : la vitesse ne dépend pas du nombre d'images par seconde
        float deltaTime = Time.deltaTime;

        Move(keyboard, mouse, deltaTime);
        Rotate(keyboard, deltaTime);
        Zoom(mouse, deltaTime);
    }
    private void Move(Keyboard keyboard, Mouse mouse, float deltaTime)
    {
        // Le nouvel Input System repère les touches par leur PLACE sur un clavier QWERTY :
        // wKey est donc la touche Z d'un clavier AZERTY, aKey la touche Q. ZQSD marche tout seul.
        Vector2 input = Vector2.zero;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        {
            input.y += 1f;
        }
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        {
            input.y -= 1f;
        }
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            input.x += 1f;
        }
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            input.x -= 1f;
        }
        
        if (_useScreenEdges)
        {
            input += GetScreenEdgeInput(mouse);
        }
        // ClampMagnitude : en diagonale, on ne va pas plus vite qu'en ligne droite
        input = Vector2.ClampMagnitude(input, 1f);
        float speed = _moveSpeed;
        if (keyboard.leftShiftKey.isPressed)
        {
            speed *= _fastMultiplier;
        }
        // transform.forward et transform.right suivent la rotation du pivot : "avancer" va toujours vers le haut de l'écran
        Vector3 direction = transform.forward * input.y + transform.right * input.x;
        Vector3 position = transform.position + direction * speed * deltaTime;
        
        transform.position = position;
    }
    
    private Vector2 GetScreenEdgeInput(Mouse mouse)
    {
        Vector2 mousePosition = mouse.position.ReadValue();
        Vector2 input = Vector2.zero;
        if (mousePosition.x <= _edgeSize)
        {
            input.x -= 1f;
        }
        else if (mousePosition.x >= Screen.width - _edgeSize)
        {
            input.x += 1f;
        }
        if (mousePosition.y <= _edgeSize)
        {
            input.y -= 1f;
        }
        else if (mousePosition.y >= Screen.height - _edgeSize)
        {
            input.y += 1f;
        }
        return input;
    }
    
    // qKey et eKey : les touches A et E d'un clavier AZERTY
    private void Rotate(Keyboard keyboard, float deltaTime)
    {
        float rotation = 0f;
        if (keyboard.qKey.isPressed)
        {
            rotation -= 1f;
        }
        if (keyboard.eKey.isPressed)
        {
            rotation += 1f;
        }
        transform.Rotate(0f, rotation * _rotationSpeed * deltaTime, 0f, Space.World);
    }

    private void Zoom(Mouse mouse, float deltaTime)
    {
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            // Mathf.Sign donne 1 ou -1 : un cran de molette = un pas, quelle que soit la souris
            _targetZoom -= Mathf.Sign(scroll) * _zoomStep;
            _targetZoom = Mathf.Clamp(_targetZoom, _minZoom, _maxZoom); //Clamp ramène _targetZoom entre ces valeurs
        }
        // Lerp : on se rapproche un peu de la cible à chaque image, le zoom est donc doux
        _currentZoom = Mathf.Lerp(_currentZoom, _targetZoom, _zoomSmoothness * deltaTime); //Mathf.Lerp(a, b, t) renvoie un point entre a et b : t = 0 donne a, t = 1 donne b, t = 0,1 donne 10 % du chemin. Ici, t vaut _zoomSmoothness * deltaTime
        ApplyZoom();
    }
    // Place la caméra en arrière du pivot, inclinée vers lui
    private void ApplyZoom()
    {
        _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        _cameraTransform.localPosition = _cameraTransform.localRotation * new Vector3(0f, 0f, -_currentZoom);
    }
}