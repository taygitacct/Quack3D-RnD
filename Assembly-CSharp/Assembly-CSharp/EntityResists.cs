using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002FD RID: 765
public class EntityResists
{
	// Token: 0x06001853 RID: 6227 RVA: 0x00096660 File Offset: 0x00094860
	public EntityResists()
	{
		this.values = new float[EntityResists.Resist_Count];
		for (int i = 0; i < this.values.Length; i++)
		{
			this.values[0] = 0f;
		}
	}

	// Token: 0x17000310 RID: 784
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

	// Token: 0x17000311 RID: 785
	public float this[CombatSolver.Element s]
	{
		get
		{
			return this.values[(int)s];
		}
		set
		{
			this.values[(int)s] = value;
		}
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x000966D0 File Offset: 0x000948D0
	public Dictionary<CombatSolver.Element, float> GetValues()
	{
		Dictionary<CombatSolver.Element, float> dictionary = new Dictionary<CombatSolver.Element, float>();
		for (int i = 0; i < this.values.Length; i++)
		{
			if (Mathf.Approximately(this.values[i], 0f))
			{
				dictionary[(CombatSolver.Element)i] = this.values[i];
			}
		}
		return dictionary;
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x0009671C File Offset: 0x0009491C
	public void SetValues(Dictionary<CombatSolver.Element, float> map)
	{
		foreach (KeyValuePair<CombatSolver.Element, float> keyValuePair in map)
		{
			this.values[(int)keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x0400124F RID: 4687
	public float[] values;

	// Token: 0x04001250 RID: 4688
	private static readonly int Resist_Count = Enum.GetValues(typeof(CombatSolver.Element)).Length;
}
