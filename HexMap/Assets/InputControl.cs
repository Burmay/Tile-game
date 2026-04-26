using UnityEngine;
using UnityEngine.InputSystem;

public class InputControl : MonoBehaviour
{
    [SerializeField] GameObject map;

    public HexGenerator generator; 
    
    public InputAction clickAction;

    void OnEnable() => clickAction.Enable();
    void OnDisable() => clickAction.Disable();


    private void Awake()
    {
        generator = FindFirstObjectByType<HexGenerator>();
        clickAction = new InputAction(type: InputActionType.Button, binding: "<Mouse>/leftButton");
    }

    void Update()
    {
        if (clickAction.WasPerformedThisFrame())
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                        
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Vector2Int index = hit.collider.GetComponent<MapButton>().Index;

                GameObject hex = generator.CreateNewHex();
                map.GetComponent<HexMap>().PlacingNewHex(index, hex);
            }    
                
        }
    }

}
