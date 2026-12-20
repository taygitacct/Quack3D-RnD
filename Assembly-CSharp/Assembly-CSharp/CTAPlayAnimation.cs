using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000B1 RID: 177
public class CTAPlayAnimation : ClientTriggerAction
{
	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000341 RID: 833 RVA: 0x00012478 File Offset: 0x00010678
	private string RandomAnim
	{
		get
		{
			int num = 0;
			foreach (AnimationType animationType in this.animations)
			{
				num += animationType.probabilty;
			}
			int num2 = UnityEngine.Random.Range(0, num);
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < this.animations.Length; j++)
			{
				num3 += this.animations[j].probabilty;
				if (num2 < num3)
				{
					num4 = j;
					break;
				}
			}
			return this.animations[num4].animName;
		}
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0001250C File Offset: 0x0001070C
	protected override void OnExecute()
	{
		switch (this.target)
		{
		case CTAPlayAnimation.Target.Everyone:
			using (IEnumerator<Entity> enumerator = Entities.Instance.AllEntities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Entity entity = enumerator.Current;
					entity.PlayAnimation(this.RandomAnim, 0.25f, -1, 0f, -1f);
				}
				return;
			}
			break;
		case CTAPlayAnimation.Target.AllFriendlies:
			break;
		case CTAPlayAnimation.Target.AllHostile:
			goto IL_C2;
		case CTAPlayAnimation.Target.TargetNPC:
			goto IL_118;
		case CTAPlayAnimation.Target.OnlyMe:
		{
			Entity me = Entities.Instance.me;
			if (me != null)
			{
				me.PlayAnimation(this.RandomAnim, 0.25f, -1, 0f, -1f);
				return;
			}
			return;
		}
		default:
			return;
		}
		using (IEnumerator<Entity> enumerator = Entities.Instance.AllEntities.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Entity entity2 = enumerator.Current;
				if (entity2.react == Entity.Reaction.Friendly)
				{
					entity2.PlayAnimation(this.RandomAnim, 0.25f, -1, 0f, -1f);
				}
			}
			return;
		}
		IL_C2:
		using (IEnumerator<Entity> enumerator = Entities.Instance.AllEntities.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Entity entity3 = enumerator.Current;
				if (entity3.react == Entity.Reaction.Hostile)
				{
					entity3.PlayAnimation(this.RandomAnim, 0.25f, -1, 0f, -1f);
				}
			}
			return;
		}
		IL_118:
		if (this.npcSpawn.State != 0)
		{
			NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.npcSpawn.ID);
			if (!npcBySpawnId.HasAggro())
			{
				npcBySpawnId.PlayAnimation(this.RandomAnim, 0.25f, -1, 0f, -1f);
				return;
			}
		}
	}

	// Token: 0x04000298 RID: 664
	public CTAPlayAnimation.Target target;

	// Token: 0x04000299 RID: 665
	public AnimationType[] animations;

	// Token: 0x0400029A RID: 666
	public NPCSpawn npcSpawn;

	// Token: 0x0400029B RID: 667
	public const float crossfadeDuration = 0.25f;

	// Token: 0x0200090B RID: 2315
	public enum Target
	{
		// Token: 0x04003BCB RID: 15307
		Everyone,
		// Token: 0x04003BCC RID: 15308
		AllFriendlies,
		// Token: 0x04003BCD RID: 15309
		AllHostile,
		// Token: 0x04003BCE RID: 15310
		TargetNPC,
		// Token: 0x04003BCF RID: 15311
		OnlyMe
	}
}
