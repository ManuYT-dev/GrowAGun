using UnityEngine;
using System.Collections;

public class SeedClass: Item
{
    public bool planted = false;
    private float stage = 0;
    public float growthtime = 180;
    public float planttime = 0;
    protected Item Gun;

    public bool TryPlant()
    {
        if (!planted)
        {
            GlobalVariables.Instance.gameManager.StartCoroutine(this.GrowthTick());
            return true;
        }
        return false;
    }
    private IEnumerator GrowthTick()
    {
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(growthtime / 3);
            Grow();
        }      
    }
    public void Grow()
    {
        stage ++;
    }
    public Item Harvest()
    {
        if (planted && stage == 3)
        {
            this.planted = false;
            this.stage = 0;
            this.planttime = 0;
            Object.Destroy(this.worldItem);
            return Gun;
        } 
        return null;
    }
}
