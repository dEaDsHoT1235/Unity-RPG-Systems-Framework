using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public LayerMask solidobjects;
    public  LayerMask longGrass;
    public GameObject gameOverPanel;


    private bool isMoving;
    private Vector2 input;
    private Animator animator;
    

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!isMoving)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            if(input.x!=0) input.y = 0; // Prevent diagonal movement
            if (input != Vector2.zero)
            {   
                animator.SetFloat("MoveX", input.x);
                animator.SetFloat("MoveY", input.y);
                if(isWalkable(transform.position + new Vector3(input.x, input.y, 0f)))
                 StartCoroutine(Move());
            }
        }
        animator.SetBool("isMoving", isMoving); 
    }

    private IEnumerator Move()
    {
        isMoving = true;
        
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + new Vector3(input.x, input.y, 0f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
        checkforencounter();
    }
    private bool isWalkable(Vector3 targetPos)
    {
        if (Physics2D.OverlapCircle((Vector2)targetPos, 0.2f, solidobjects) != null)
        {
            return false;
        }
        // Implement your logic to check if the target position is walkable
        // For example, you can use Raycast or check against a grid system
        return true; // Placeholder, always returns true
    }

    private void checkforencounter()
    {
        if (Physics2D.OverlapCircle((Vector2)transform.position, 0.2f, longGrass) != null)
        {
            if (Random.Range(1, 101) <= 50) // 50% chance
            {
                Debug.Log("Encounter triggered!");
                Debug.Log("Encounter triggered! Player will die and show Game Over.");
                StartCoroutine(DeathSequence());
            }
        }
    }

    private IEnumerator DeathSequence()
{
    isMoving = false;

    // Play animator trigger if you use it
    if (animator != null)
    {
        animator.SetBool("isMoving", false);
        animator.SetTrigger("Die");
    }

    yield return new WaitForSeconds(0f);

    // Pause the game
    Time.timeScale = 0f;

    // Show UI panel
    gameOverPanel.SetActive(true);

    // Disable player movement script
    enabled = false;
}

}