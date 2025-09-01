using System;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;
    public virtual void UseItem()
    {
        Debug.Log("Using item: " + Name);
    }
    public virtual void PickUp()
    {
        Sprite itemIcon = GetComponent<Image>().sprite;
        if (ItemPickupUIController.instance != null)
        {
            SoundEffectManager.Play("ItemPickup",true);
            ItemPickupUIController.instance.ShowItemPickup(Name, itemIcon);
        }
    }
}
