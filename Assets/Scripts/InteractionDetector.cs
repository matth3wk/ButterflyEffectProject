using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null; //closest interactable object in range
    public GameObject interactionIcon; //icon that appears when player is in range of interactable object
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionIcon.SetActive(false);//hide the interaction icon on start
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            interactableInRange?.Interact();//if interactableInRange is not null, call Interact method
            if(!interactableInRange.CanInteract())//if the interactable object can no longer be interacted with
            {
                interactionIcon.SetActive(false);//hide the interaction icon straight away
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())//if the object has IInteractable component and can be interacted with
        {
            interactableInRange = interactable;
            interactionIcon.SetActive(true);//show the interaction icon
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)//if the object has IInteractable component and is the same as the current interactable object
        {
            interactableInRange = null;
            interactionIcon.SetActive(false);//hide the interaction icon
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
