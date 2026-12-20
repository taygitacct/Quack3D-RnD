using System;
using UnityEngine;

// Token: 0x0200068D RID: 1677
public class UIInventoryUseItem : UIItem
{
	// Token: 0x06002DEF RID: 11759 RVA: 0x00124894 File Offset: 0x00122A94
	public override void Init(Item item)
	{
		base.Init(item);
		Player me = Entities.Instance.me;
		this.spell = SpellTemplates.Get(((InventoryItem)item).SpellID, me.effects, me.ScaledClassRank, me.EquippedClassID, 0);
		float spellTimestamp = Game.Instance.combat.GetSpellTimestamp(this.spell);
		float spellCooldown = Game.Instance.combat.GetSpellCooldown(this.spell);
		this.CoolDown(spellTimestamp, spellCooldown);
	}

	// Token: 0x06002DF0 RID: 11760 RVA: 0x00124910 File Offset: 0x00122B10
	public void Update()
	{
		if (this.remainingCoolDown <= 0f)
		{
			return;
		}
		this.remainingCoolDown -= Time.deltaTime;
		if (this.remainingCoolDown < 0f)
		{
			this.remainingCoolDown = 0f;
			this.CD.gameObject.SetActive(false);
			return;
		}
		this.CD.fillAmount = this.remainingCoolDown / this.totalCoolDown;
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x00124980 File Offset: 0x00122B80
	public void CoolDown(float timeStamp, float cooldown)
	{
		if (timeStamp > 0f && cooldown > 0f && GameTime.realtimeSinceServerStartup - timeStamp < cooldown)
		{
			this.totalCoolDown = cooldown;
			this.remainingCoolDown = cooldown - (GameTime.realtimeSinceServerStartup - timeStamp);
			if (this.remainingCoolDown > 0f)
			{
				this.CD.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x04002BD3 RID: 11219
	public UISprite CD;

	// Token: 0x04002BD4 RID: 11220
	public float totalCoolDown;

	// Token: 0x04002BD5 RID: 11221
	public float remainingCoolDown;

	// Token: 0x04002BD6 RID: 11222
	public SpellTemplate spell;
}
