using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Variables de física y velocidad
    private Rigidbody2D playerBody;
    public float speed = 5.0f;
    private Vector2 movement;

    // VAriables de Audio y Visuales
    public AudioClip actionSound;
    public AudioSource audioSource;
    public Transform weaponTransform;
    private bool isAttacking = false;

    private void Start()
    {
        playerBody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Espadazo
        if (Input.GetKeyDown(KeyCode.Space) && !isAttacking)
        {
            StartCoroutine(GolpeVisual());
        }
    }

    private void FixedUpdate()
    {
        playerBody.linearVelocity = movement.normalized * speed;
    }

    // Rutina para el espazo
    private IEnumerator GolpeVisual()
    {
        isAttacking = true;
        audioSource.PlayOneShot(actionSound, 0.5f);

        Vector3 posicionOriginal = weaponTransform.localPosition;
        Quaternion rotacionOriginal = weaponTransform.localRotation;

        weaponTransform.localRotation = Quaternion.Euler(0, 0, -90);

        weaponTransform.localPosition = new Vector3(0.4f, -0.3f, posicionOriginal.z);

        yield return new WaitForSeconds(0.15f);

        weaponTransform.localPosition = posicionOriginal;
        weaponTransform.localRotation = rotacionOriginal;
        
        isAttacking = false;
    }
}