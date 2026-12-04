using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody2D))]
public class TankController : NetworkBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] float enableGyroAngleMax = 90f;
    [SerializeField] Vector2 pushForceFactor = Vector2.one;
    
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

	void OnCollisionEnter2D(Collision2D collision)
	{
        if (!IsOwner) return;
		Debug.Log(gameObject + " collide with: " + collision.collider + " is " + IsServer + IsClient + IsOwner);
        if (collision.collider.tag == "Tank")
        {
            Rigidbody2D colliderRb = collision.collider.attachedRigidbody;
            Vector2 push = colliderRb.linearVelocity * colliderRb.mass * pushForceFactor;
            Debug.Log("push force: " + push);
            rb.AddForce(push);
        }
        ;
	}
}