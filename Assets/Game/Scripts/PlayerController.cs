using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    public float thrustForce = 1f;
    public float maxSpeed = 5f;

    // public GameObject boosterFlame;
    public GameObject trailPrefab;
    private GameObject currentTrail; 
    public Transform trailPoint; 
    private Animator anim;

    Rigidbody2D rb;
    private float lastWallSound = -1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;

            rb.AddForce(direction * thrustForce);
        }

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // boosterFlame.SetActive(true);
            bool ThrustActive = true;
            anim.SetBool("Thrust", ThrustActive);
            currentTrail = Instantiate(trailPrefab, trailPoint.transform.position, Quaternion.identity, transform);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            // boosterFlame.SetActive(false);
            bool ThrustActive = false;
            anim.SetBool("Thrust", ThrustActive);
            DetachTrail();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            if (Time.time - lastWallSound > 0.2f)
            {
                lastWallSound = Time.time;
                AudioManager.Instance.PlayWallHit();
            }
        }
        else if (collision.gameObject.GetComponent<Obstacle>() != null)
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlayDeath(transform.position);

            if (gameManager != null) gameManager.GameOver();
            Destroy(gameObject);
        }
    }

    void DetachTrail() 
    {
        if (currentTrail == null) return;

        currentTrail.transform.SetParent(null); // stop following the ship
        var tr = currentTrail.GetComponent<TrailRenderer>();
        tr.emitting = false; // no new points
        Destroy(currentTrail, tr.time); // will remove once fully faded
        currentTrail = null;
    }
}

