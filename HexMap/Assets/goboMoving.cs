using UnityEngine;

public class goboMoving : MonoBehaviour
{
    [SerializeField] float speed = 0.1f;
    private Light dLihgt;

    void Awake()
    {
        dLihgt = GetComponent<Light>();
    }

    void Update()
    {
        Vector2 offset = dLihgt.transform.position;

        offset.y += -speed * Time.deltaTime;

        dLihgt.transform.position = offset;
    }
}
