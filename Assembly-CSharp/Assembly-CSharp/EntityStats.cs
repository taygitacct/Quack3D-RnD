using System;
using StatCurves;

// Token: 0x020002FE RID: 766
public class EntityStats
{
	// Token: 0x0600185B RID: 6235 RVA: 0x00096793 File Offset: 0x00094993
	public EntityStats()
	{
		this.values = new float[EntityStats.Stat_Count];
		this.values[10] = 6.5f;
	}

	// Token: 0x17000312 RID: 786
	public float this[int i]
	{
		get
		{
			return this.values[i];
		}
		set
		{
			this.values[i] = value;
		}
	}

	// Token: 0x17000313 RID: 787
	public float this[Stat s]
	{
		get
		{
			return this[(int)s];
		}
		set
		{
			this[(int)s] = value;
		}
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x000967E1 File Offset: 0x000949E1
	public float[] GetValues()
	{
		return this.values;
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x000967E9 File Offset: 0x000949E9
	public void SetValues(float[] values)
	{
		this.values = values;
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x000967F2 File Offset: 0x000949F2
	public static bool DoesCreatePopup(Stat stat)
	{
		return stat == Stat.Health || stat == Stat.Resource;
	}

	// Token: 0x04001251 RID: 4689
	private float[] values;

	// Token: 0x04001252 RID: 4690
	private static readonly int Stat_Count = Enum.GetValues(typeof(Stat)).Length;
}
