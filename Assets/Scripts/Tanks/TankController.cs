using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody2D))]
public class TankController : NetworkBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float enableGyroAngleMax = 90f;
    
    Rigidbody2D rb;

    void Start()
    {
        InputManager.EnableGyro(enableGyroAngleMax);
        rb = GetComponent<Rigidbody2D>();
        if (IsOwner) PovManager.Instance.Follow(gameObject);
    }

    void Update()
    {
        rb.AddForce(moveSpeed * Time.deltaTime * InputManager.ReadMovement2D());
        //Vector2 axis = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        //if (axis != Vector2.zero) Debug.Log("axis is moving here:" + axis);
    	//rb.AddForce(moveSpeed * Time.deltaTime * axis);
    }
}