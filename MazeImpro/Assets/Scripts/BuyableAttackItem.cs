using UnityEngine;

public class BuyableAttackItem : MonoBehaviour, IBuyableItem
{
    public float damageIncrease = 5f;
    private bool purchased = false;
    public GameObject textDisplay; // Объект с текстом

    public void Purchase()
    {
        if (purchased) return;
        var player = FindObjectOfType<PlayerMove>();
        if (player != null)
        {
            player.IncreaseDamage(damageIncrease);
            purchased = true;
            Debug.Log($"Куплено увеличение урона на {damageIncrease}");
            Destroy(gameObject);
        }
    }

    public void OnHoverEnter()
    {
        if (textDisplay != null)
            textDisplay.SetActive(true);
    }

    public void OnHoverExit()
    {
        if (textDisplay != null)
            textDisplay.SetActive(false);
    }
}