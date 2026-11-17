using UnityEngine;

public class ControleurTopdown : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _rotationSpeed = 100f;

    private Rigidbody _rbPlayer;
    private Vector3 _direction;

    private void Awake()
    {
        _rbPlayer = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //lecture des touches
        _direction = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));

        //normalisation de la vélocité
        _direction = Vector3.ClampMagnitude(_direction, 1f);
    }

    void FixedUpdate()
    {
        if (_direction == Vector3.zero) return;

        //rotation sur l'axe y uniquement
        float rotation = Input.GetAxis("Horizontal");
        _rbPlayer.transform.Rotate(0f, rotation * _rotationSpeed * Time.fixedDeltaTime, 0f);

        //déplacement
        float move = Input.GetAxis("Vertical");
        _rbPlayer.MovePosition(_rbPlayer.position + transform.forward * move * _speed * Time.fixedDeltaTime);
    }
}
