using UnityEngine;


[System.Serializable]
public class ItemDetails
{
    public int itemCode;
    public ItemType itemType;
    public string itemDecription;
    public Sprite itemSprite;
    public string itemLongDecription;
    public short itemUseGribRadius;
    public float itemUseRadius;
    public bool isStaringItem;
    public bool canBePickedUp;
    public bool canBeDropped;
    public bool canBeEaten;
    public bool canBeCarried;

}
