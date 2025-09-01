using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float moveSpeed = 5f;//Declare a variable for movespeeed & make accessible in editor
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    private bool playingFootsteps = false;
    public float footstepSpeed = 0.5f;//time between each footstep sound
    void Start()
    {
        //Gets the attribute of the Object
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    [System.Obsolete]
    void Update()
    {
        if( PauseController.IsGamePaused)
        {

            rb.velocity = Vector2.zero;//Stops the player from moving
            animator.SetBool("isWalking", false);
            StopFootSteps();

            return;
        }
        rb.linearVelocity = moveInput * moveSpeed;

        animator.SetBool("isWalking", rb.linearVelocity.magnitude > 0);//if character is moving, set isWalking to true
        //start footsteps
        if (rb.linearVelocity.magnitude > 0 && !playingFootsteps)
        {
            StartFootSteps();
        }
        else if (rb.linearVelocity.magnitude == 0)
        {
            StopFootSteps();
        }
    }
    public void Move(InputAction.CallbackContext context)
    {
        //Initialise walking to true
        if (context.canceled)//If you are not walking
        {
            //Change the varaibles in the animator to reflect the current state
            //You are no longer walking so take the last input. Defaults to 0 if you have never walked
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
        moveInput = context.ReadValue<Vector2>();//Allows for player movement
        animator.SetFloat("InputX", moveInput.x);//Updates variables in animator whilst you are moving
        animator.SetFloat("InputY", moveInput.y);
    }
    void StartFootSteps()
    {
        playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footstepSpeed);
    }
    void StopFootSteps()
    {
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootstep));
    }
    void PlayFootstep()
    {
        SoundEffectManager.Play("Footsteps",true);
    }
}
