using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ControleurTopdown : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _rotationSpeed = 320f; // degrés de rotation par frame

    private Rigidbody _rb;
    private Vector3 _inputVector;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // Initialisation des lectures des touches
        _inputVector = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        // On normalise la vélocité ici 
        _inputVector = Vector3.ClampMagnitude(_inputVector, 1f); 
    }

    private void FixedUpdate()
    {
        if (_inputVector == Vector3.zero) return;

        // On controle la direction et la vélocité
        _rb.MovePosition(_rb.position + _inputVector * _speed * Time.fixedDeltaTime);

        // Rotation progressive vers la direction du déplacement
        Quaternion cible = Quaternion.LookRotation(_inputVector);
        _rb.MoveRotation(Quaternion.RotateTowards(_rb.rotation, cible, _rotationSpeed * Time.fixedDeltaTime));
    }
}

