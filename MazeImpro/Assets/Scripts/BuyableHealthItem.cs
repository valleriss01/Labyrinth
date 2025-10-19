using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BuyableHealthItem : MonoBehaviour, IBuyableItem
{
    public float healthIncrease = 20f;
    private bool purchased = false;
    public GameObject textDisplay; // Объект с текстом

    public void Purchase()
    {
        if (purchased) return;
        var player = FindObjectOfType<PlayerMove>();
        if (player != null)
        {
            player.IncreaseHealth(healthIncrease);
            purchased = true;
            Debug.Log($"Куплено увеличение здоровья на {healthIncrease}");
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