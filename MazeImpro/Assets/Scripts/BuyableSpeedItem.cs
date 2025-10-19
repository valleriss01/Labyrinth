using UnityEngine;

public class BuyableSpeedItem : MonoBehaviour, IBuyableItem
{
    public float speedIncrease = 2f;
    private bool purchased = false;
    public GameObject textDisplay; // Объект с текстом

    public void Purchase()
    {
        if (purchased) return;
        var player = FindObjectOfType<PlayerMove>();
        if (player != null)
        {
            player.IncreaseSpeed(speedIncrease);
            purchased = true;
            Debug.Log($"Куплено увеличение скорости на {speedIncrease}");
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