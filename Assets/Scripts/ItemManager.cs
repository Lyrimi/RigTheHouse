using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemManager : MonoBehaviour
{

    [SerializeField] public List<ItemData> _items = new();
    [SerializeField] private Transform _cardPackMove;
    [SerializeField] private ItemManager _carditemManager;
    [SerializeField] private Transform _carditemstartPos;
    public ComboScreen comboScreen;
    private InputAction _moveAction;
    private InputAction _sellectAction;

    private int index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _sellectAction = InputSystem.actions.FindAction("Select");
        _moveAction.performed += Move;
        _sellectAction.performed += SelectItem;

    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnDestroy()
    {
        _moveAction.performed -= Move;
        _sellectAction.performed -= SelectItem;
    }

    public void Init()
    {
        if (index < 0 || index > _items.Count)
        {
            return;
        }
        _items[index].IsSelected = true;
    }

    void OnEnable()
    {
        if (index < 0 || index >= _items.Count)
        {
            return;
        }

        if (_items[index].gameObject.activeInHierarchy)
        {
            _items[index].IsSelected = true;
        }

    }
    void OnDisable()
    {
        if (index < 0 || index >= _items.Count)
        {
            return;
        }
        if (_items[index].gameObject.activeInHierarchy)
        {
            _items[index].IsSelected = false;
        }
    }



    void Move(InputAction.CallbackContext callbackContext)
    {
        if (gameObject == null) { return; }
        if (gameObject.activeInHierarchy == false || !gameObject.activeSelf)
        {
            return;
        }
        Vector2 value = callbackContext.ReadValue<Vector2>();
        Move((int)value.x); //
    }

    public void Move(int value)
    {
        _items[index].IsSelected = false;
        index = value switch
        {
            1 => Mathf.Min(index + 1, _items.Count - 1),
            -1 => Mathf.Max(index - 1, 0),
            _ => index,
        };
        _items[index].IsSelected = true;
    }

    void SelectItem(InputAction.CallbackContext callbackContext)
    {
        if (gameObject.activeInHierarchy == false || !gameObject.activeSelf)
        {
            return;
        }

        var selectItem = _items[index].GetComponent<CardPackSelect>();
        if (selectItem)
        {
            selectItem.MovePoint = _cardPackMove;
            selectItem.StartPos = _carditemstartPos;
            selectItem.CarditemManager = _carditemManager;
            selectItem.ShopItemManager = this;
        }
        _items[index].Activate?.Invoke();
    }
}
