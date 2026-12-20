using System;
using UnityEngine;

// Token: 0x020001A7 RID: 423
public class NPCStatePlayParticle : MonoBehaviour
{
	// Token: 0x06000710 RID: 1808 RVA: 0x00022E6A File Offset: 0x0002106A
	private void Awake()
	{
		this.spawn.StateUpdated += this.OnNPCStateUpdate;
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00022E84 File Offset: 0x00021084
	private void OnNPCStateUpdate(byte state)
	{
		if (state == this.state)
		{
			foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
			{
				particleSystem.Stop();
				particleSystem.Play();
			}
		}
	}

	// Token: 0x040005E5 RID: 1509
	public NPCSpawn spawn;

	// Token: 0x040005E6 RID: 1510
	public byte state;
}
