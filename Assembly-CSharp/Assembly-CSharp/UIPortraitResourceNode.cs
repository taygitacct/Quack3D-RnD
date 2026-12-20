using System;
using StatCurves;
using UnityEngine;

// Token: 0x020006BF RID: 1727
public class UIPortraitResourceNode : MonoBehaviour
{
	// Token: 0x060031F4 RID: 12788 RVA: 0x0015FCC5 File Offset: 0x0015DEC5
	public void Awake()
	{
		this.root.SetActive(false);
	}

	// Token: 0x060031F5 RID: 12789 RVA: 0x0015FCD4 File Offset: 0x0015DED4
	public void Init(ResourceNode resourceNode)
	{
		this.root.SetActive(true);
		Action<bool> visibleUpdated = this.VisibleUpdated;
		if (visibleUpdated != null)
		{
			visibleUpdated(true);
		}
		this.resourceNode = resourceNode;
		this.usagesTotal = resourceNode.usagesTotal;
		this.UpdateResourceNodeLevel();
		this.UpdateTradeSkillIcon();
		ResourceNode resourceNode2 = this.resourceNode;
		resourceNode2.UsageUpdate = (Action)Delegate.Combine(resourceNode2.UsageUpdate, new Action(this.OnUsageUpdate));
		this.OnUsageUpdate();
	}

	// Token: 0x060031F6 RID: 12790 RVA: 0x0015FD4C File Offset: 0x0015DF4C
	public void Close()
	{
		this.root.SetActive(false);
		if (this.resourceNode != null)
		{
			ResourceNode resourceNode = this.resourceNode;
			resourceNode.UsageUpdate = (Action)Delegate.Remove(resourceNode.UsageUpdate, new Action(this.OnUsageUpdate));
		}
		this.resourceNode = null;
		Action<bool> visibleUpdated = this.VisibleUpdated;
		if (visibleUpdated == null)
		{
			return;
		}
		visibleUpdated(false);
	}

	// Token: 0x060031F7 RID: 12791 RVA: 0x0015FDB4 File Offset: 0x0015DFB4
	private void OnUsageUpdate()
	{
		if (this.root.activeSelf)
		{
			string text = "";
			TradeSkillType tradeSkill = this.resourceNode.tradeSkill;
			if (tradeSkill != TradeSkillType.Fishing)
			{
				if (tradeSkill == TradeSkillType.Mining)
				{
					text = "Ore";
				}
			}
			else
			{
				text = "Fish";
			}
			this.labelUsages.text = string.Concat(new string[]
			{
				this.resourceNode.usages.ToString(),
				" / ",
				this.usagesTotal.ToString(),
				" ",
				text
			});
			this.sliderUsages.value = (float)this.resourceNode.usages / (float)this.usagesTotal;
			this.sliderDeduction.value = (float)this.resourceNode.usages / (float)this.usagesTotal;
		}
	}

	// Token: 0x060031F8 RID: 12792 RVA: 0x0015FE83 File Offset: 0x0015E083
	private void UpdateResourceNodeLevel()
	{
		this.labelPower.text = this.resourceNode.power.ToString();
	}

	// Token: 0x060031F9 RID: 12793 RVA: 0x0015FEA0 File Offset: 0x0015E0A0
	private void UpdateTradeSkillIcon()
	{
		this.spriteIcon.spriteName = "Icon-Class-" + Enum.GetName(typeof(TradeSkillType), this.resourceNode.tradeSkill);
	}

	// Token: 0x04002FE4 RID: 12260
	public GameObject root;

	// Token: 0x04002FE5 RID: 12261
	public UILabel labelPower;

	// Token: 0x04002FE6 RID: 12262
	public UILabel labelUsages;

	// Token: 0x04002FE7 RID: 12263
	public UISprite spriteIcon;

	// Token: 0x04002FE8 RID: 12264
	public UISlider sliderDeduction;

	// Token: 0x04002FE9 RID: 12265
	public UISlider sliderUsages;

	// Token: 0x04002FEA RID: 12266
	public Action<bool> VisibleUpdated;

	// Token: 0x04002FEB RID: 12267
	private ResourceNode resourceNode;

	// Token: 0x04002FEC RID: 12268
	private int usagesTotal;
}
