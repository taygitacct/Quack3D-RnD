using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002A2 RID: 674
[Serializable]
public class SavedLightProbeData : ScriptableObject
{
	// Token: 0x060014BF RID: 5311 RVA: 0x0007D778 File Offset: 0x0007B978
	public void CreateProbeData(int id, string name, LightProbes probes)
	{
		int num = this.ProbeData.FindIndex((probedata x) => x.id == id);
		if (num == -1)
		{
			this.ProbeData.Add(new probedata
			{
				id = id,
				name = name,
				bakedProbes = probes,
				Count = 0
			});
			return;
		}
		this.ProbeData[num] = new probedata
		{
			id = id,
			name = name,
			bakedProbes = probes,
			Count = 0
		};
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x0007D814 File Offset: 0x0007BA14
	public void InsertProbes(LightProbes bakedProbes, int id)
	{
		for (int i = 0; i < this.ProbeData.Count; i++)
		{
			if (this.ProbeData[i].id == id)
			{
				this.ProbeData[i].bakedProbes = bakedProbes;
			}
		}
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x0007D860 File Offset: 0x0007BA60
	public LightProbes bakedProbes(int id)
	{
		for (int i = 0; i < this.ProbeData.Count; i++)
		{
			if (this.ProbeData[i].id == id)
			{
				return this.ProbeData[i].bakedProbes;
			}
		}
		return null;
	}

	// Token: 0x04000EEC RID: 3820
	public List<probedata> ProbeData;
}
