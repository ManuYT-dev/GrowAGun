using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AmmoSellerUI:MonoBehaviour
{
    public List<BulletSection> bullets;

    private int section = 0;
    private int idx = 0;

    private bool showingFunds = false;

    public Player Player;

    public void SelectSection(int section)
    {
        this.section = section;
    }

    public void SelectIndex(int idx)
    {
        this.idx = idx;
        TryBuy();
    }

    private void TryBuy()
    {
        if (this.Player == null)
            return;
        else if (this.bullets == null)
            return;
        else if (this.bullets[this.section].Bulletsection[this.idx] == null)
            return;
        else if (this.bullets[this.section].Bulletsection[this.idx].Price > this.Player.Money)
        {
            if (!this.showingFunds)
                GlobalVariables.Instance.gameManager.StartCoroutine(this.showInsufficientFunds());
        }
        else
        {
            BulletScriptable currentBullet = this.bullets[this.section].Bulletsection[this.idx];
            this.Player.Money -= currentBullet.Price;

            if (GlobalVariables.Instance.AmmoReserves.TryGetValue(currentBullet.bulletType, out AmmoStack[] ammoStacks) && ammoStacks != null)
            {
                int bulletidx = Array.FindIndex(ammoStacks, bullet => bullet.bulletID == currentBullet.bulletID);

                if (bulletidx != -1)
                {
                    AmmoStack bullet = ammoStacks[bulletidx];
                    ammoStacks[bulletidx] = new(bullet.Bullets + currentBullet.GainPerBatch, bullet.bulletID);
                }
            }
        }      
    }


    private IEnumerator showInsufficientFunds(float time = 3f)
    {
        Debug.Log("[i] Showing InsufficientFunds");
        this.showingFunds = true;

        Transform insufficientfundsTransform = this.transform.Find("InsufficientFunds");
        TMP_Text text = insufficientfundsTransform.GetComponent<TMP_Text>();
        insufficientfundsTransform.gameObject.SetActive(true);

        Color color = text.color;
        color.a = 1f;
        text.color = color;

        float timePassed = 0f;

        while (timePassed < time)
        {
            timePassed += Time.deltaTime;

            float alpha = 1f - (timePassed / time);
            color.a = alpha;
            text.color = color;

            yield return null;
        }

        color.a = 0f;
        text.color = color;

        insufficientfundsTransform.gameObject.SetActive(false);

        this.showingFunds = false;
        Debug.Log("[i] Stoped showing InsufficientFunds");
    }

    [Serializable]
    public class BulletSection
    {
        public List<BulletScriptable> Bulletsection = new();
    }
}
