using UnityEngine;

[RequireComponent(typeof(Camera))]
public class InteractionHandler : MonoBehaviour
{
    [Tooltip("Максимальная дистанция взаимодействия")]
    public float maxDistance = 3f;

    [Tooltip("Слои, по которым можно взаимодействовать")]
    public LayerMask interactableLayer = ~0; // Взаимодействие с любыми слоями по умолчанию

    private Camera cam;
    private IBuyableItem currentHover; // Текущая подсвечиваемая интеракция

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("InteractionHandler: нет Camera на объекте!");
        }
    }

    void Update()
    {
        HandleHover(); // Проверяем наведение курсора на интерактивные объекты

        if (Input.GetMouseButtonDown(0)) // ЛКМ для взаимодействия
        {
            TryInteract();
        }
    }

    private void HandleHover()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayer))
        {
            var item = hit.collider.GetComponent<IBuyableItem>();
            if (item != null)
            {
                if (currentHover != item)
                {
                    // Отключаем старую подсветку, если есть
                    currentHover?.OnHoverExit();

                    // Активируем новую подсветку
                    currentHover = item;
                    currentHover.OnHoverEnter();
                }
                return;
            }
        }

        // Если ничего не найдено, убираем подсветку
        if (currentHover != null)
        {
            currentHover.OnHoverExit();
            currentHover = null;
        }
    }

    private void TryInteract()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayer))
        {
            var item = hit.collider.GetComponent<IBuyableItem>();
            if (item != null)
            {
                item.Purchase();
                currentHover = null; // Объект будет уничтожен, убираем ссылку
            }
        }
    }
}