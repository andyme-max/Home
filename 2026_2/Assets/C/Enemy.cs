
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public Transform player;
    public DialogueBox dialogueBox;

    public Transform[] patrolPoints;
    private int patrolIndex = 0;

    private Rigidbody2D rb;

    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    private Sprite[] currentSprites;
    private float frameTimer = 0f;
    private int frameIndex = 0;
    public float frameTime = 0.15f;

    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        currentSprites = downSprites;
    }

    void FixedUpdate()
    {
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = player.position - transform.position;

        if (toPlayer.magnitude <= chaseRange)
        {
            rb.linearVelocity = toPlayer.normalized * moveSpeed;
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[patrolIndex] == null)
            {
                NextPatrolPoint();
                continue;
            }


            Vector2 toPoint =
                (Vector2)patrolPoints[patrolIndex].position - rb.position;

            if (toPoint.magnitude > 0.1f)
            {
                rb.linearVelocity = toPoint.normalized * moveSpeed;
                return;
            }

            NextPatrolPoint();
        }

        rb.linearVelocity = Vector2.zero;
    }

    void NextPatrolPoint()
    {
        patrolIndex++;

        if (patrolIndex >= patrolPoints.Length)
        {
            patrolIndex = 0;
        }
    }

    void Update()
    {
        Vector2 direction = rb.linearVelocity;

        if (direction.sqrMagnitude > 0.01f)
        {
            Sprite[] nextSprites;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                if (direction.x < 0)
                    nextSprites = leftSprites;
                else
                    nextSprites = rightSprites;
            }
            else
            {
                if (direction.y > 0)
                    nextSprites = upSprites;
                else
                    nextSprites = downSprites;
            }

            if (currentSprites != nextSprites)
            {
                currentSprites = nextSprites;
                frameIndex = 0;
                frameTimer = 0f;
            }
        }

        if (currentSprites == null || currentSprites.Length == 0)
            return;

        if (direction.sqrMagnitude > 0.01f)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex++;

                if (frameIndex >= currentSprites.Length)
                    frameIndex = 0;
            }
        }
        else
        {
            frameIndex = 0;
            frameTimer = 0f;
        }

        sr.sprite = currentSprites[frameIndex];
    }
}
