using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Vector3 _position = new Vector3(0f ,10f ,-5f);
    [SerializeField] private Transform _player;
    [SerializeField] private float _smoothTime = 0.10f;

    private Vector3 followVelocity;

    private void LateUpdate()
    {
        if (_player == null)
            return;

        Vector3 desiredPosition = _player.transform.position + _player.transform.rotation * _position;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            _smoothTime, // Intertie
            Mathf.Infinity, // Vitesse maximale
            Time.deltaTime); // Maj des frames

        transform.LookAt(_player);
    }
}
