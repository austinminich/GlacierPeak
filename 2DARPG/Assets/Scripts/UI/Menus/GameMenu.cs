using System.Collections.Generic;
using UnityEngine;

public abstract class GameMenu : MonoBehaviour
{
    protected Stack<GameObject> _menuStack;

    protected virtual void Awake()
    {
        _menuStack = new Stack<GameObject>();
    }

    public virtual void OpenSubMenu(GameObject menu)
    {
        if (_menuStack.Count > 0)
        {
            _menuStack.Peek().SetActive(false);
        }
        _menuStack.Push(menu);
        menu.SetActive(true);

        if (_menuStack.Count <= 0) {
            Debug.LogError($"{this.name}._menuStack got to size: {_menuStack.Count}");
        }
    }
}
