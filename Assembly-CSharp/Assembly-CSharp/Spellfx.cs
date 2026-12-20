using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020002CB RID: 715
public class Spellfx : MonoBehaviour
{
	// Token: 0x06001571 RID: 5489 RVA: 0x000821A2 File Offset: 0x000803A2
	private void Start()
	{
		Spellfx.Count++;
		this.duration = 0f;
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x000821BC File Offset: 0x000803BC
	private void Update()
	{
		this.prevDuration = this.duration;
		this.duration += Time.deltaTime;
		this.CheckForImpacts();
		if (!this.LiveForever)
		{
			this.LifeTime -= Time.deltaTime;
			if (this.LifeTime <= 0f)
			{
				Util.SafeDestroy(base.gameObject);
			}
		}
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x0008221F File Offset: 0x0008041F
	private void OnDestroy()
	{
		if (this.target != null)
		{
			this.target.DeathEvent -= this.OnTargetDeath;
		}
		Spellfx.Count--;
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x0008224C File Offset: 0x0008044C
	public void Init(Entity target, KeyframeSpellData initSpellData, SpellAction spellAction)
	{
		this.target = target;
		target.DeathEvent += this.OnTargetDeath;
		if (initSpellData != null && initSpellData.spellAction.usesFXImpacts)
		{
			this.spellData = new KeyframeSpellData(initSpellData);
			this.spellData.caster.ClearKeyframeSpellData();
		}
		this.eventTrigger = base.gameObject.GetComponent<EffectEventTrigger>();
		if (this.eventTrigger != null)
		{
			float? num;
			if (spellAction == null)
			{
				num = null;
			}
			else
			{
				AuraTemplate aura = spellAction.aura;
				num = ((aura != null) ? new float?(aura.duration) : null);
			}
			float num2 = num ?? 1f;
			this.eventTrigger.Init(num2);
		}
		if (this.impacts == null || this.impacts.Length == 0)
		{
			this.ImpactTarget(1, 1f);
			return;
		}
		for (int i = 0; i < this.impacts.Length; i++)
		{
			float item = 0f;
			string[] array = this.impacts[i].Replace(" ", "").Split(',', StringSplitOptions.None);
			if (array.Length != 0)
			{
				item = Convert.ToSingle(array[0], CultureInfo.InvariantCulture);
			}
			float item2 = 1f / (float)this.impacts.Length;
			if (array.Length > 1)
			{
				item2 = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
			}
			this.impactTimes.Add(item);
			this.impactStatPercents.Add(item2);
		}
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x000823CC File Offset: 0x000805CC
	private void CheckForImpacts()
	{
		if (this.target == null || this.spellData == null || !this.spellData.spellAction.usesFXImpacts)
		{
			return;
		}
		for (int i = 0; i < this.impactTimes.Count; i++)
		{
			float num = this.impactTimes[i];
			bool flag = this.prevDuration < num && this.duration >= num;
			bool flag2 = num == 0f && this.prevDuration == 0f && this.duration > num;
			if ((flag || flag2) && this.impactStatPercents.Count > i)
			{
				this.ImpactTarget(this.impactTimes.Count, this.impactStatPercents[i]);
			}
		}
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x0008248B File Offset: 0x0008068B
	private void ImpactTarget(int totalImpacts, float statDeltaPercent)
	{
		if (this.spellData == null || !this.spellData.spellAction.usesFXImpacts)
		{
			return;
		}
		this.target.HandleSpellImpact(this.spellData, Entity.ImpactSource.FX, totalImpacts, statDeltaPercent);
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x000824BC File Offset: 0x000806BC
	private void OnTargetDeath(Entity _)
	{
		if (this.eventTrigger != null)
		{
			this.eventTrigger.ForceEffectsEnd();
		}
	}

	// Token: 0x04001007 RID: 4103
	public static int Count;

	// Token: 0x04001008 RID: 4104
	public Spellfx.AttachSpot spot;

	// Token: 0x04001009 RID: 4105
	public bool isSticky;

	// Token: 0x0400100A RID: 4106
	public bool rotateWithSpot;

	// Token: 0x0400100B RID: 4107
	public float LifeTime = 1f;

	// Token: 0x0400100C RID: 4108
	public bool LiveForever;

	// Token: 0x0400100D RID: 4109
	public string[] impacts;

	// Token: 0x0400100E RID: 4110
	private List<float> impactTimes = new List<float>();

	// Token: 0x0400100F RID: 4111
	private List<float> impactStatPercents = new List<float>();

	// Token: 0x04001010 RID: 4112
	private float duration;

	// Token: 0x04001011 RID: 4113
	private float prevDuration;

	// Token: 0x04001012 RID: 4114
	private Entity target;

	// Token: 0x04001013 RID: 4115
	private KeyframeSpellData spellData;

	// Token: 0x04001014 RID: 4116
	private EffectEventTrigger eventTrigger;

	// Token: 0x02000A79 RID: 2681
	public enum AttachSpot
	{
		// Token: 0x04004200 RID: 16896
		Base,
		// Token: 0x04004201 RID: 16897
		Head,
		// Token: 0x04004202 RID: 16898
		Cast,
		// Token: 0x04004203 RID: 16899
		Hit
	}
}
