using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
     Rigidbody rb;
    [SerializeField] InputAction action;
    [SerializeField] InputAction jumpAction;
    public float jumpForce = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        action.Enable();

        PickupObjectEvent evt = new PickupObjectEvent();
        evt.pickUpName = "speed";
        evt.points = 10;

        EventManager.Broadcast(evt);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 moveValue = action.ReadValue<Vector2>();

        Vector3 movement = new Vector3(moveValue.x, 0, moveValue.y);

        Vector2 jump = jumpAction.ReadValue<Vector2>();

        Vector3 jumpMovement = new Vector3(transform.position.x, 0, transform.position.z);

        rb.AddForce(movement, ForceMode.Force + 1);

        rb.AddForce(jumpMovement, ForceMode.Force);
        

        
    }

   



}
