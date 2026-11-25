using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem InventoryInstance { get; set; }

    public GameObject inventoryScreenUI;
    public bool isOpen;


    private void Awake()
    {
        if (InventoryInstance != null && InventoryInstance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            InventoryInstance = this;
        }
    }


    void Start()
    {
        isOpen = false;
    }


    void Update()
    {

        if (Input.GetKeyDown(KeyCode.I) && !isOpen)
        {
            OpenInventory();
        }
    }
    public void OpenInventory()
    {
        if (!isOpen)
        {
            inventoryScreenUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
            isOpen = true;

        }
        else if (Input.GetKeyDown(KeyCode.I) && isOpen)
        {
            inventoryScreenUI.SetActive(false);
            isOpen = false;
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
    }

}
