using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public class SavePoint : MonoBehaviour, IBuyableItem
{
    [SerializeField] GameObject hintUI;      // Canvas/Text, который показываем/прячем
    [SerializeField] Text    hintText;       // сам UI Text
    [SerializeField] string  hoverMessage = "Press LMB to Save";
    [SerializeField] string  savedMessage = "Game Saved!";

    void Start()
    {
        hintUI.SetActive(false);
    }

    public void OnHoverEnter()
    {
        hintText.text = hoverMessage;
        hintUI.SetActive(true);
    }

    public void OnHoverExit()
    {
        hintUI.SetActive(false);
    }

    public void Purchase()
    {
        GameSaver.Instance.SaveGame();
        // показываем сообщение об успешном сохранении
        hintText.text = savedMessage;
        // можно автоматически скрыть через пару секунд
        Invoke(nameof(HideHint), 1.5f);
    }

    void HideHint()
    {
        hintUI.SetActive(false);
    }
}