using UnityEngine;

public class Inventory : MonoBehaviour
{
    private int cartCount = 0;
    public void AddKeyCard()
    {
        cartCount++;
    }

    public int GetKeyCardCount()
    {
        return cartCount;
    }
}
