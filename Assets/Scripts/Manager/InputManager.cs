using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InputManager : MonoBehaviour
{
    public static InputManager Instance=>instance;
    private static InputManager instance;

    public bool IsUIOpen { get; set; } = false;

    public float ClickInterval = 0.5f;
    private float lastClickTime = 0;
    void Awake()
    {
        instance = this;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !CameraManager.Instance.isScreenClick&&!IsUIOpen)
        {
            if (Time.time - lastClickTime >= ClickInterval && !EventSystem.current.IsPointerOverGameObject())
            {
                lastClickTime = Time.time;
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100))
                {
                    GridHelper grid = hit.collider.GetComponent<GridHelper>();
                    if (grid != null)
                    {
                        if (GroupManager.Instance != null)
                        {
                            GroupManager.Instance.OnGridClicked(grid);
                        }
                        else
                        {
                            Debug.LogError("GroupManager.Instance is null");
                        }
                    }
                }
            }
        }


        if (Input.GetKeyDown(KeyCode.I))//背包角色面板
        {

            if (UIPartyCharacterManager.Instance.partyCharacterPanel.activeSelf && !UIPartyInventoryManager.Instance.partyInventoryPanel.activeSelf)
            {
                UIPartyInventoryManager.Instance.UpdatePartyInventoryPanelVisibility();

            }
            else if (!UIPartyCharacterManager.Instance.partyCharacterPanel.activeSelf && UIPartyInventoryManager.Instance.partyInventoryPanel.activeSelf)
            {
                UIPartyCharacterManager.Instance.UpdatePartyCharacterPanelVisibility();
            }

            else
            {
                UIPartyCharacterManager.Instance.UpdatePartyCharacterPanelVisibility();
                UIPartyInventoryManager.Instance.UpdatePartyInventoryPanelVisibility();
            }

        }

        if(UIPartyCharacterManager.Instance.partyCharacterPanel.activeSelf || UIPartyInventoryManager.Instance.partyInventoryPanel.activeSelf)
        {
            IsUIOpen = true;
        }
        else
        {
            IsUIOpen = false;
        }
    }
}
