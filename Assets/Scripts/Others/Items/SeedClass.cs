using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System;

public class SeedClass: Item
{
    public bool planted = false;
    public float growthtime = 180;
    public float planttime = 0;

    protected GameObject Gun;
    protected SeedScriptables seedScriptables;

    private float stage = 0;
    private Pot potclass;
    private WorldItem potworlditem;

    protected SeedClass() : base() { }

    public SeedClass(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup(this.worldItem, itemScriptable);
    }

    public SeedClass(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup(worldItem, itemScriptable);
    }

    private void Setup(WorldItem worlditem, ItemScriptable itemscriptable)
    {
        if (worldItem == null)
        {
            Debug.LogWarning("[w] worlditem is null");
            return;
        }

        this.worldItem.EventUpdate += TryPlant;
        
        this.seedScriptables = itemscriptable as SeedScriptables;
        this.growthtime = seedScriptables.Growthtime;
        this.Gun = seedScriptables.Weapon;
        
    }

    public void TryPlant()
    {
        if (this.worldItem.IsEquipped && !planted)
        {
            Ray ray = new(GlobalVariables.Instance.CurrentCamera.transform.position, GlobalVariables.Instance.CurrentCamera.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, 5f))
            {
                if (hit.collider.gameObject.tag == "Pot")
                {
                    Debug.Log("[i] Looking at Pot");
                    this.potworlditem = hit.collider.GetComponent<WorldItem>();
                    this.potclass = potworlditem.ItemData as Pot;

                    if (!this.potclass.HasSeed)
                    {
                        InputHandler.Items.Primary.performed -= GiveToPot;
                        InputHandler.Items.Primary.performed += GiveToPot;
                    }
                }
            }
            else
            {
                this.potworlditem = null;
                this.potclass = null;
                InputHandler.Items.Primary.performed -= GiveToPot;
            }
        }            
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

    public void Harvest()
    {
        if (planted && stage == 3)
        {
            this.planted = false;
            this.stage = 0;
            this.planttime = 0;

            GameObject weapon = UnityEngine.Object.Instantiate(this.Gun);
            weapon.transform.SetPositionAndRotation(this.worldItem.transform.position, this.worldItem.transform.rotation);

            UnityEngine.Object.Destroy(this.worldItem.gameObject);        
        } 
    }

    public void GiveToPot(InputAction.CallbackContext callbackContext)
    {       
        this.worldItem.transform.SetParent(this.potworlditem.transform);
        this.worldItem.transform.localPosition = new(0f, 0.2f, 0f);

        GlobalVariables.Instance.gameManager.StartCoroutine(this.GrowthTick());

        this.potclass.HasSeed = true;
        this.planted = true;

        InputHandler.Items.Primary.performed -= GiveToPot;
    }
}
