using System;
using System.Collections.Generic;
using AQ3DServer.GameServer.CommClasses;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020002D9 RID: 729
public class Aura
{
	// Token: 0x060015E7 RID: 5607 RVA: 0x00087448 File Offset: 0x00085648
	public Aura(ComAura comAura)
	{
		if (comAura == null)
		{
			return;
		}
		this.ID = comAura.auraId;
		this.caster = Entities.Instance.GetEntity(comAura.casterType, comAura.casterId);
		if (this.caster == null)
		{
			return;
		}
		this.spellT = SpellTemplates.Get(comAura.spellTemplateId, this.caster.effects, this.caster.ScaledClassRank, this.caster.EquippedClassID, 0);
		this.spellAction = this.spellT.GetActionById(comAura.spellActionId);
		this.template = this.spellAction.aura;
		this.aoeLocations = (comAura.aoeLocations ?? new List<AoeLocation>());
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x00087516 File Offset: 0x00085716
	public void Init()
	{
		this.CreateFx();
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x00087520 File Offset: 0x00085720
	private void CreateFx()
	{
		foreach (AoeLocation aoeLocation in this.aoeLocations)
		{
			if (aoeLocation != null)
			{
				AoeShape aoeById = this.spellAction.GetAoeById(aoeLocation.aoeId, aoeLocation.isAura);
				if (aoeById != null)
				{
					if (aoeById.isFixed)
					{
						this.CreateFixedFx(aoeLocation, aoeById);
					}
					else
					{
						this.CreateFollowFx(aoeLocation, aoeById);
					}
				}
			}
		}
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x000875A4 File Offset: 0x000857A4
	private void CreateFixedFx(AoeLocation aoeLocation, AoeShape aoe)
	{
		if (string.IsNullOrEmpty(aoe.aoeFX))
		{
			return;
		}
		GameObject gameObject = SpellFXContainer.mInstance.CreateFXAtPosition(aoe.aoeFX, aoeLocation.position + aoeLocation.randomOffset, aoeLocation.rotation, this.spellAction);
		if (gameObject == null)
		{
			return;
		}
		this.allAoeFx.Add(gameObject);
		if (string.IsNullOrEmpty(aoe.aoeSFX))
		{
			return;
		}
		AudioManager.PlaySfx(new AudioClipSettings(aoe.aoeSFX, AudioClipSettings.CombatSfxType(this.caster.isMe), 0f, null, gameObject.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x0008765C File Offset: 0x0008585C
	private void CreateFollowFx(AoeLocation aoeLocation, AoeShape aoe)
	{
		Entity entity = Entities.Instance.GetEntity(aoeLocation.aoeSourceType, aoeLocation.aoeSourceId);
		List<GameObject> list = SpellFXContainer.mInstance.CreateEntityFX(entity, this.caster.isMe, aoe.aoeFX, null, null, null, true);
		if (list == null)
		{
			return;
		}
		foreach (GameObject gameObject in list)
		{
			this.allAoeFx.Add(gameObject);
			if (!string.IsNullOrEmpty(aoe.aoeSFX))
			{
				AudioManager.PlaySfx(new AudioClipSettings(aoe.aoeSFX, AudioClipSettings.CombatSfxType(this.caster.isMe || entity.isMe), 0f, null, gameObject.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			}
		}
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x00087748 File Offset: 0x00085948
	public void Destroy()
	{
		foreach (GameObject gameObject in this.allAoeFx)
		{
			if (gameObject != null)
			{
				Util.SafeDestroy(gameObject);
			}
		}
	}

	// Token: 0x040010B0 RID: 4272
	public readonly int ID;

	// Token: 0x040010B1 RID: 4273
	public readonly Entity caster;

	// Token: 0x040010B2 RID: 4274
	public readonly AuraTemplate template;

	// Token: 0x040010B3 RID: 4275
	public readonly SpellTemplate spellT;

	// Token: 0x040010B4 RID: 4276
	public readonly SpellAction spellAction;

	// Token: 0x040010B5 RID: 4277
	public readonly List<AoeLocation> aoeLocations = new List<AoeLocation>();

	// Token: 0x040010B6 RID: 4278
	private List<GameObject> allAoeFx = new List<GameObject>();

	// Token: 0x02000A86 RID: 2694
	public enum Operation
	{
		// Token: 0x0400423C RID: 16956
		Remove,
		// Token: 0x0400423D RID: 16957
		Add
	}
}
