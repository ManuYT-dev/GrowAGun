using System.Collections.Generic;
using UnityEngine;

public class Merchant : Interactable
{
    protected List<List<Item>> buyables;
    protected GameObject uiPage;
    protected Item selectedbuyable;

    public void Select(int kind, int idx)
    {
        selectedbuyable = buyables[kind][idx];
    }

    public void TryBuyItem()
    {
        if (selectedbuyable == null)
        {
            return;
        }
        else if (selectedbuyable != null && )
        {
            
        }
    }
}
