using UnityEngine;

public class ProtoNPC : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    Rigidbody2D rb;
    [SerializeField] Transform player;
    private Vector2 direction;
    private float timer;
    private float randomDuration;
    private int randomChoice;

    [Header("[TANK SETTINGS]")]
    [SerializeField] private float distance;
    [SerializeField] private LayerMask hitLayers;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ChooseObjective();
    }

    void Update()
    {
        timer += Time.deltaTime;

        //Random choice of direction
        if (randomChoice == 0)
            direction = ((Vector2)player.position - rb.position).normalized; //Go towards player
        else if (randomChoice == 1)
            direction = (rb.position - (Vector2)player.position).normalized;//Go away from player

        //else random direction

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, distance, hitLayers); //check if a wall is forward
        Debug.DrawRay(transform.position, direction.normalized * distance, hit ? Color.green : Color.red);
        if (hit.collider)
        {
            ChooseObjective(); //if yes, changes direction
            return;
        }

        if(timer <= randomDuration)
            rb.AddForce(moveSpeed * Time.deltaTime * direction);
        else
            ChooseObjective();
        
    }

    void ChooseObjective()
    {
        timer = 0;
        randomChoice = Random.Range(0, 5);
        randomDuration = Random.Range(0.5f, 4f);
        direction = new Vector2(Random.Range(0, 360), Random.Range(0, 360)).normalized;
    }
}

