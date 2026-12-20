using System;
using System.Collections.Generic;
using StatCurves;
using UnityEngine;

// Token: 0x020006CD RID: 1741
public class UIRankXPBar : MonoBehaviour
{
	// Token: 0x06003291 RID: 12945 RVA: 0x001646A8 File Offset: 0x001628A8
	private void Awake()
	{
		for (int i = 0; i < this.numberOfIndexes - 1; i++)
		{
			UISprite item = UnityEngine.Object.Instantiate<UISprite>(this.DividerSpritesPrefab, new Vector2(0f, 0f), Quaternion.identity, base.transform);
			this.DividerUISprites.Add(item);
		}
		this.UpdateBar(Session.MyPlayerData.CurrentClass.ClassID, Session.MyPlayerData.EquippedClassXP, false);
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x00164720 File Offset: 0x00162920
	private void OnEnable()
	{
		Session.MyPlayerData.ClassXPUpdated += this.OnClassXPUpdated;
		Session.MyPlayerData.ClassEquipped += this.ClassEquipped;
		UIWidget container = this.Container;
		container.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(container.onChange, new UIWidget.OnDimensionsChanged(this.ResizeXPBar));
	}

	// Token: 0x06003293 RID: 12947 RVA: 0x00164780 File Offset: 0x00162980
	private void OnDisable()
	{
		Session.MyPlayerData.ClassXPUpdated -= this.OnClassXPUpdated;
		Session.MyPlayerData.ClassEquipped -= this.ClassEquipped;
		UIWidget container = this.Container;
		container.onChange = (UIWidget.OnDimensionsChanged)Delegate.Remove(container.onChange, new UIWidget.OnDimensionsChanged(this.ResizeXPBar));
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x001647E0 File Offset: 0x001629E0
	private void OnClassXPUpdated(int classID, int classXP)
	{
		if (classID == Session.MyPlayerData.EquippedClassID)
		{
			this.UpdateBar(classID, classXP, true);
		}
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x001647F8 File Offset: 0x001629F8
	private void ClassEquipped(int id)
	{
		this.UpdateBar(id, Session.MyPlayerData.EquippedClassXP, false);
	}

	// Token: 0x06003296 RID: 12950 RVA: 0x0016480C File Offset: 0x00162A0C
	private void ResizeXPBar()
	{
		this.viewSize = this.Container.localSize;
		int num = (int)this.viewSize.x;
		this.Slider.backgroundWidget.width = num;
		this.Slider.foregroundWidget.width = num - 2;
		this.GreyInnerBar.width = num;
		float num2 = this.viewSize.x / (float)this.numberOfIndexes;
		for (int i = 0; i < this.DividerUISprites.Count; i++)
		{
			this.DividerUISprites[i].transform.localPosition = new Vector2((float)(i + 1) * num2, 7f);
		}
	}

	// Token: 0x06003297 RID: 12951 RVA: 0x001648BC File Offset: 0x00162ABC
	private void UpdateBar(int classID, int classXP, bool animate = true)
	{
		int equippedClassRank = Session.MyPlayerData.EquippedClassRank;
		int classTier = CombatClass.GetClassByID(classID).ClassTier;
		this.FillEndAmount = ClassRanks.GetRankXPPercent(classXP, equippedClassRank);
		if (equippedClassRank >= 100)
		{
			this.BarName.text = "";
			this.Slider.value = 1f;
			this.FillEndAmount = 1f;
			this.Text.text = "MAX";
		}
		else
		{
			this.BarName.text = Entities.Instance.me.CombatClass.Name + " Rank " + equippedClassRank.ToString();
			this.Text.text = (this.FillEndAmount * 100f).ToString("0.0") + "%";
		}
		if (animate)
		{
			this.UISliderAnimation.Animate(this.Slider, this.FillEndAmount, 0.5f, (int)this.viewSize.x, false, this.ParticleAccentOnBar);
			return;
		}
		this.Slider.value = this.FillEndAmount;
	}

	// Token: 0x04003085 RID: 12421
	public UILabel Text;

	// Token: 0x04003086 RID: 12422
	public UILabel BarName;

	// Token: 0x04003087 RID: 12423
	public UIProgressBar Slider;

	// Token: 0x04003088 RID: 12424
	public UISliderAnimation UISliderAnimation;

	// Token: 0x04003089 RID: 12425
	public UISprite GreyInnerBar;

	// Token: 0x0400308A RID: 12426
	public UIWidget Container;

	// Token: 0x0400308B RID: 12427
	public ParticleAccentOnBar ParticleAccentOnBar;

	// Token: 0x0400308C RID: 12428
	private Vector2 viewSize;

	// Token: 0x0400308D RID: 12429
	private float FillEndAmount;

	// Token: 0x0400308E RID: 12430
	public UISprite DividerSpritesPrefab;

	// Token: 0x0400308F RID: 12431
	private List<UISprite> DividerUISprites = new List<UISprite>();

	// Token: 0x04003090 RID: 12432
	private int numberOfIndexes = 10;
}
