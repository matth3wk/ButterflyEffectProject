using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool IsOpened { get; private set; }
    public string ChestID { get; private set; }
    public GameObject itemPrefab; //Item that drops from the chest
    public Sprite openedSprite;

    void Start()
    {
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject);//Unique id
    }
    public void Interact()
    {
        Debug.Log("Trying to interact with the chest.");
        if (!CanInteract()) return;
        OpenChest();
        //open chest

    }
    public bool CanInteract()
    {
        return !IsOpened;//If chest is not opened
    }
    private void OpenChest()
    {
        //setopened
        SetOpened(true);
        SoundEffectManager.Play("Chest",false);

        //drop item
        if (itemPrefab)//check if itemPrefab is not null
        {//vector 3.down will make it appear 1 below chest position. Quaternion.identity is the default rotation
            GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
            droppedItem.GetComponent<BounceEffect>().StartBounce();
        }
    }
    public void SetOpened(bool opened)
    {
        //IsOpened = opened; is being done here:if (IsOpened=opened)
        if (IsOpened = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedSprite;
        }
    }
}
