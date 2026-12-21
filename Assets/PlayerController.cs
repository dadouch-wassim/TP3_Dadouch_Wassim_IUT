using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public float jumpForce = 6f;
    public float airJumpForce = 5f;
    public int maxAirJumps = 1;

    public Transform cam;
    public TextMeshProUGUI scoreText;
    public GameObject winText;

    private Rigidbody _rb;
    private int _airJumpsLeft;
    private bool _isGrounded;
    private int _score = 0;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _airJumpsLeft = maxAirJumps;
        scoreText.text = "Score : 0";
        winText.SetActive(false);
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        _rb.AddForce((forward * v + right * h) * speed);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_isGrounded)
            {
                Jump(jumpForce);
            }
            else if (_airJumpsLeft > 0)
            {
                _airJumpsLeft--;
                Jump(airJumpForce);
            }
        }
    }

    private void Jump(float force)
    {
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0, _rb.linearVelocity.z);
        _rb.AddForce(Vector3.up * force, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Sol"))
        {
            _isGrounded = true;
            _airJumpsLeft = maxAirJumps;
        }
        else if (collision.gameObject.CompareTag("Mur"))
        {
            GameManager.Instance.Restart();
            Destroy(gameObject);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Sol"))
            _isGrounded = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube"))
        {
            Destroy(other.gameObject);
            _score++;
            scoreText.text = "Score : " + _score;
        }
        else if (other.CompareTag("Fin"))
        {
            winText.SetActive(true);
        }
    }
}