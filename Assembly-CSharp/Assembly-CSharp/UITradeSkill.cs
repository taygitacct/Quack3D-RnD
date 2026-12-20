using System;
using StatCurves;
using UnityEngine;

// Token: 0x020006D9 RID: 1753
public class UITradeSkill : MonoBehaviour
{
	// Token: 0x06003311 RID: 13073 RVA: 0x00167FA0 File Offset: 0x001661A0
	public void Init(TradeSkillType type)
	{
		this.type = type;
		if (type == TradeSkillType.Fishing)
		{
			this.skill.text = "Fishing";
			this.icon.spriteName = "Icon-FishingRod";
			return;
		}
		if (type != TradeSkillType.Mining)
		{
			return;
		}
		this.skill.text = "Mining (Coming Soon)";
		this.icon.spriteName = "Icon-FishingRod";
	}

	// Token: 0x06003312 RID: 13074 RVA: 0x00168000 File Offset: 0x00166200
	public void Load(Player player)
	{
		if (player.isMe)
		{
			int num = Session.MyPlayerData.tradeSkillXP[this.type];
			int num2 = Session.MyPlayerData.tradeSkillXPToLevel[this.type];
			this.xp.text = num.ToString() + " / " + num2.ToString();
			this.xpBar.value = (float)num / (float)num2;
			this.xp.gameObject.SetActive(true);
		}
		else
		{
			this.xpBar.value = 0f;
			this.xp.gameObject.SetActive(false);
		}
		if (player.tradeSkillLevel[this.type] >= 50)
		{
			this.xpBar.value = 1f;
			this.xp.gameObject.SetActive(false);
		}
		this.level.text = player.tradeSkillLevel[this.type].ToString();
	}

	// Token: 0x04003101 RID: 12545
	public UILabel level;

	// Token: 0x04003102 RID: 12546
	public UILabel skill;

	// Token: 0x04003103 RID: 12547
	public UILabel xp;

	// Token: 0x04003104 RID: 12548
	public UISlider xpBar;

	// Token: 0x04003105 RID: 12549
	public UISprite icon;

	// Token: 0x04003106 RID: 12550
	private TradeSkillType type;
}
