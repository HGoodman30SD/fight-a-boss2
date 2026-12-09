/*****************************************************
- This script is attached to the player
- Its purpose is to move the player towards the location of
- the mouse cursor and to destroy the player (with visual and
- sound effects) if it collides with anything in the scene.
 *
- [Your Name]
- [Current Date] v1.0
 *****************************************************/

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 5f;
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private AudioClip explosionSound;

    private Rigidbody2D playerRB;
    private Camera mainCam;

    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    void FixedUpdate()
    {
        MovePlayerToMouse();
    }

    private void MovePlayerToMouse()
    {
        if (Mouse.current == null) return;

        // Convert mouse screen position to 2D world position
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        mouseScreenPos.z = Mathf.Abs(mainCam.transform.position.z);
        Vector2 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);

        // Calculate direction on the 2D plane
        Vector2 direction = (mouseWorldPos - playerRB.position).normalized;

        // Rotate and move toward cursor
        transform.up = direction;
        playerRB.AddForce(direction * thrustForce);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
        }

        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);
        }

        GameManager.gameOver = true;
        Destroy(gameObject);
    }
}