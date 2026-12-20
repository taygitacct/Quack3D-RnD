using System;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;

// Token: 0x020002D1 RID: 721
public class AoeShape
{
	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x060015A2 RID: 5538 RVA: 0x000837DE File Offset: 0x000819DE
	[JsonIgnore]
	public Vector3 StartPosition
	{
		get
		{
			return new Vector3(this.xOffset, 0f, this.zOffset);
		}
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x000837F8 File Offset: 0x000819F8
	public float GetRadius(Entity caster, Entity aoeSource)
	{
		float num = this.radius;
		NPC npc = caster as NPC;
		if (npc != null)
		{
			NpcSpell currentNpcSpell = npc.GetCurrentNpcSpell();
			if (currentNpcSpell != null)
			{
				num *= currentNpcSpell.SpellOptions.aoeRadiusMultiplier;
			}
		}
		if (caster == aoeSource)
		{
			num += caster.combatRadius;
		}
		return num * caster.statsCurrent[Stat.AoeRadiusBonus];
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0008384C File Offset: 0x00081A4C
	public float GetMinRadius(Entity caster, Entity aoeSource)
	{
		float num = this.minRadius;
		NPC npc = caster as NPC;
		if (npc != null)
		{
			NpcSpell currentNpcSpell = npc.GetCurrentNpcSpell();
			if (currentNpcSpell != null)
			{
				num *= currentNpcSpell.SpellOptions.aoeRadiusMultiplier;
			}
		}
		if (caster == aoeSource && num > 0f)
		{
			num += caster.combatRadius;
		}
		return num;
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x00083898 File Offset: 0x00081A98
	public Vector3 GetPositionBySource(Entity caster, Entity aoeSource)
	{
		return this.GetPositionBySource(caster, aoeSource, aoeSource);
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x000838A4 File Offset: 0x00081AA4
	public Vector3 GetPositionBySource(Entity caster, Entity aoeSource, Entity aimTarget)
	{
		Quaternion forwardDirection = AoeShape.GetForwardDirection(caster, aimTarget);
		Vector3 point = new Vector3(this.xOffset, 0f, this.zOffset);
		return aoeSource.position + forwardDirection * point;
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x000838E3 File Offset: 0x00081AE3
	public Quaternion GetRotationBySource(Entity caster, Entity aoeSource)
	{
		return this.GetRotationBySource(caster, aoeSource, aoeSource);
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x000838EE File Offset: 0x00081AEE
	public Quaternion GetRotationBySource(Entity caster, Entity aoeSource, Entity aimTarget)
	{
		return AoeShape.GetForwardDirection(caster, aimTarget) * Quaternion.Euler(0f, (float)this.startAngle, 0f);
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x00083914 File Offset: 0x00081B14
	public float GetYRotation(Entity caster, Entity aoeSource)
	{
		return this.GetRotationBySource(caster, aoeSource).eulerAngles.y;
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x00083938 File Offset: 0x00081B38
	private static Quaternion GetForwardDirection(Entity caster, Entity aimTarget)
	{
		Vector3 vector = aimTarget.position - caster.position;
		vector.y = 0f;
		Quaternion result = caster.rotation;
		if (caster != aimTarget && vector != Vector3.zero)
		{
			result = Quaternion.LookRotation(vector);
		}
		return result;
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00083984 File Offset: 0x00081B84
	public BaseTelegraph GetTelegraph(Entity caster, Entity aoeSource)
	{
		float num = this.GetRadius(caster, aoeSource);
		float num2 = this.GetMinRadius(caster, aoeSource);
		BaseTelegraph result;
		switch (this.type)
		{
		case AoeShape.Type.Circle:
			result = new CircleTelegraph(this.StartPosition, (float)this.startAngle, num2, num, this.mainTexture);
			break;
		case AoeShape.Type.Cone:
			result = new ConeTelegraph(this.StartPosition, (float)this.startAngle, this.width, num2, num, this.mainTexture);
			break;
		case AoeShape.Type.Line:
			result = new RectTelegraph(this.StartPosition, (float)this.startAngle, new Vector2(this.width, num - num2));
			break;
		default:
			return null;
		}
		return result;
	}

	// Token: 0x0400104E RID: 4174
	public const float Default_Height = 10f;

	// Token: 0x0400104F RID: 4175
	public int ID;

	// Token: 0x04001050 RID: 4176
	public bool isAura;

	// Token: 0x04001051 RID: 4177
	public AoeShape.Type type;

	// Token: 0x04001052 RID: 4178
	public float xOffset;

	// Token: 0x04001053 RID: 4179
	public float zOffset;

	// Token: 0x04001054 RID: 4180
	public int startAngle;

	// Token: 0x04001055 RID: 4181
	public float width;

	// Token: 0x04001056 RID: 4182
	public float height = 10f;

	// Token: 0x04001057 RID: 4183
	public float radius;

	// Token: 0x04001058 RID: 4184
	public float minRadius;

	// Token: 0x04001059 RID: 4185
	public string mainTexture;

	// Token: 0x0400105A RID: 4186
	public bool isFixed;

	// Token: 0x0400105B RID: 4187
	public float randomOffsetRadius;

	// Token: 0x0400105C RID: 4188
	public string aoeFX;

	// Token: 0x0400105D RID: 4189
	public string aoeSFX;

	// Token: 0x02000A7C RID: 2684
	public enum Type
	{
		// Token: 0x0400420B RID: 16907
		Circle,
		// Token: 0x0400420C RID: 16908
		Cone,
		// Token: 0x0400420D RID: 16909
		Line
	}
}
