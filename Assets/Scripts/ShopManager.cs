using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ShopManager : MonoBehaviour
{
    int shopGold = 100; // Example starting gold for the shop
    int potionPrice = 15;
    int requestedQuantity = 4;

    Dictionary<string, int> inventory = new Dictionary<string, int>();

    [SerializeField] private TMP_Text potionStockText;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text dialogueText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log("Shop Manager started with gold: " + shopGold);
        goldText.text = "Gold: " + shopGold;

        inventory.Add("Potion", 10);
        //Debug.Log("Potion stock: " + inventory["Potion"]);

        inventory.Add("Sword", 5);
        //Debug.Log("Sword stock: " + inventory["Sword"]);

        potionStockText.text = "Potions: " + inventory["Potion"];

        dialogueText.text = "Customer: I'd like " + requestedQuantity + " potions, please!";

    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool PurchasePotion(int quantity)
    {
        bool canBuy = quantity > 0 && inventory["Potion"] >= quantity;

        if (canBuy)
        {
            inventory["Potion"] -= quantity;
            shopGold += potionPrice * quantity;
            potionStockText.text = "Potions: " + inventory["Potion"];
            goldText.text = "Gold: " + shopGold;

            Debug.Log("Purchase allowed");
            Debug.Log("Remaining Potion stock: " + inventory["Potion"]);
            
        }
        else
        {
            Debug.Log("Purchase rejected");
        }

        return canBuy;
    }

    public void FulfillCustomerOrder()
    {
        bool canPurchase = PurchasePotion(requestedQuantity);

        if (canPurchase)
        {
            dialogueText.text = "Customer: Thank you! I'll be back!";
        }
        else
        {
            dialogueText.text = "Customer: Oh no! Not enough potions!";
        }
        
    }
}
