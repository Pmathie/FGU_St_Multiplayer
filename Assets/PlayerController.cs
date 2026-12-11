using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class PlayerController : NetworkBehaviour
{
    public float moveSpeed;
    public float gravity = -9.81f;
    public float jumpForce = 5f;
    private float verticalVelocity;
    private CharacterController characterController;
    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }
    private void Update()
    {
        //Vi gemmer movement inputtet fra tastatur eller kontroller i 2 variabler
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        //Vi sætter movement inputtet sammen til en ny vector
        Vector3 input = new Vector3(horizontal, 0, vertical);
        
        //Vi begrænser vores vektor til en længde på 1, så vi ikke bevæger os hurtigere frem, når vi bevæger os diagonalt
        input = Vector3.ClampMagnitude(input, 1f);

        Camera mainCamera = Camera.main;

        //Vi gemmer retningen, som kameraet vender, så vi altid kan bevæge os i den retning, kameraet vender
        Vector3 forward = mainCamera.transform.forward;
        Vector3 right = mainCamera.transform.right;

        //Vi sætter y-retningen til 0, så vi ikke bevæger os op eller ned, når kameraet kigger op eller ned
        forward.y = 0f;
        right.y = 0f;

        //Vi normaliserer vektoren, så vi altid bevæger os lige langt uanset hvor vi kigger hen
        forward.Normalize();
        right.Normalize();

        //Vi kombinerer retningen vores kamera vender med vores moveInput, så vi bevæger os i den retning, vi kigger
        Vector3 moveDirection = forward * input.z + right*input.x;

        //Hvis vores karakter er grounded, sætter vi verticalVelocity til -2, så vi altid bliver trykket en lille smule ned mod jorden
        if (characterController.isGrounded)
        {
            verticalVelocity = -2f;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalVelocity = jumpForce;
            }
        }
        else
        {
            // Vi tilføjer vores gravity til vores verticalVelocity hver eneste frame og ganger med Time.deltaTime for at gøre det
            // framerate-uafhængig. Vi tilføjer kun stigende gravity, hvis vi IKKE er groundede. 
            verticalVelocity += gravity * Time.deltaTime;
            //Vi klamper vores verticalVelocity så vi ikke bliver ved med at falde med stigende hastighed.
            Mathf.Clamp(verticalVelocity, -1000f, 1000f);
        }

        //Vi sætter y-værdien på vores movedirection til det samme som vores verticalVelocity og tilføjer på den måde tyngdekraft.
        moveDirection.y = verticalVelocity;

        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);






    }
}