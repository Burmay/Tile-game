using UnityEngine;

public class LightGoboMoving : MonoBehaviour
{
    [SerializeField] private float _speed = 0.1f;
    [SerializeField] private Light _dLight;

    private void Update()
    {
        Vector2 offset = _dLight.transform.position;

        offset.y += -_speed * Time.deltaTime;

        _dLight.transform.position = offset;
    }
}
