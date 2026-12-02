using UnityEngine;

public class Inventory : MonoBehaviour
{
    // clé que l'on récupère pour se stocker dans l'inventaire

    private int cartCount = 0;

    public void AddKeyCard()
    {
        cartCount++;
    }

    public int GetKeyCardCount()
    {
        return cartCount;
    }

    public bool UseKeyCards(int amount)
    {
        if (cartCount < amount)
            return false;

        cartCount -= amount;
        return true;
    }
}
