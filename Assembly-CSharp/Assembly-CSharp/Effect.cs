using System;
using Assets.Scripts.Game;

// Token: 0x020002F0 RID: 752
public class Effect
{
	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x060016AD RID: 5805 RVA: 0x0008D2FB File Offset: 0x0008B4FB
	public Entity caster
	{
		get
		{
			return Entities.Instance.GetEntity(this.casterType, this.casterID);
		}
	}

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x060016AE RID: 5806 RVA: 0x0008D314 File Offset: 0x0008B514
	// (remove) Token: 0x060016AF RID: 5807 RVA: 0x0008D34C File Offset: 0x0008B54C
	public event Action Updated;

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x060016B0 RID: 5808 RVA: 0x0008D384 File Offset: 0x0008B584
	// (remove) Token: 0x060016B1 RID: 5809 RVA: 0x0008D3BC File Offset: 0x0008B5BC
	public event Action Destroyed;

	// Token: 0x060016B2 RID: 5810 RVA: 0x0008D3F4 File Offset: 0x0008B5F4
	public Effect(ComEffect e)
	{
		this.ID = e.ID;
		this.template = EffectTemplates.Get(e.templateID, e.upgradeID, 0);
		this.duration = e.duration;
		this.stacks = e.stacks;
		this.casterID = e.casterID;
		this.casterType = e.casterType;
		this.timestampApplied = e.timestampApplied;
		this.clientTimeApplied = e.timestampApplied;
		this.template.spellHighlightID = e.spellHighlightID;
		this.template.grantedSpellID = e.grantedSpellID;
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x0008D49C File Offset: 0x0008B69C
	public void Update(ComEffect e)
	{
		float num = this.timestampApplied;
		this.timestampApplied = e.timestampApplied;
		if (num < e.timestampApplied)
		{
			this.clientTimeApplied = GameTime.realtimeSinceServerStartup;
		}
		this.stacks = e.stacks;
		Action updated = this.Updated;
		if (updated == null)
		{
			return;
		}
		updated();
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x0008D4EA File Offset: 0x0008B6EA
	public void Destroy()
	{
		Action destroyed = this.Destroyed;
		if (destroyed == null)
		{
			return;
		}
		destroyed();
	}

	// Token: 0x04001140 RID: 4416
	public int ID;

	// Token: 0x04001141 RID: 4417
	public float timestampApplied;

	// Token: 0x04001142 RID: 4418
	public int stacks = 1;

	// Token: 0x04001143 RID: 4419
	public float duration;

	// Token: 0x04001144 RID: 4420
	public float clientTimeApplied;

	// Token: 0x04001145 RID: 4421
	public int casterID;

	// Token: 0x04001146 RID: 4422
	public Entity.Type casterType;

	// Token: 0x04001149 RID: 4425
	public EffectTemplate template;

	// Token: 0x02000A9E RID: 2718
	public enum Operation
	{
		// Token: 0x040042C6 RID: 17094
		Remove,
		// Token: 0x040042C7 RID: 17095
		Add,
		// Token: 0x040042C8 RID: 17096
		Update,
		// Token: 0x040042C9 RID: 17097
		Immune
	}
}
