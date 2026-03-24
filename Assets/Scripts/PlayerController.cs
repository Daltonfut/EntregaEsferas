using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody rb;
    private Vector2 moveInput;
    private int score = 0;
    private int totalCollectibles;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        totalCollectibles = GameObject.FindGameObjectsWithTag("Collectible").Length;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.AddForce(new Vector3(moveInput.x, 0, moveInput.y) * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            other.gameObject.SetActive(false);
            score++;
            Debug.Log("Esfera recogida: " + score);

            if (score >= totalCollectibles)
            {
                string currentScene = SceneManager.GetActiveScene().name;

                if (currentScene == "Nivel1")
                {
                    SceneManager.LoadScene("Nivel2");
                }
                else if (currentScene == "Nivel2")
                {
                    SceneManager.LoadScene("Victoria");
                }
                else
                {
                    Debug.LogWarning("Escena no contemplada para cambio de nivel.");
                }
            }
        }

        if (other.CompareTag("Muerte"))
        {
            Debug.Log("Player tocó zona de muerte");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}