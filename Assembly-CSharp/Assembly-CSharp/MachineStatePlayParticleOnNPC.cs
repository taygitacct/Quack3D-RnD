using System;
using UnityEngine;

// Token: 0x02000186 RID: 390
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Play Particle On NPC")]
public class MachineStatePlayParticleOnNPC : MachineState
{
	// Token: 0x0600061E RID: 1566 RVA: 0x0001C19F File Offset: 0x0001A39F
	private void Start()
	{
		this.particleSystems = base.TargetTransform.GetComponentsInChildren<ParticleSystem>();
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateUpdate(this.InteractiveObject.State);
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x0001C1DA File Offset: 0x0001A3DA
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x0001C1F4 File Offset: 0x0001A3F4
	private void OnMachineStateUpdate(byte state)
	{
		if (state == this.State)
		{
			NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.spawn.ID);
			if (npcBySpawnId != null && npcBySpawnId.serverState != Entity.State.Dead)
			{
				base.TargetTransform.position = npcBySpawnId.position;
			}
			else
			{
				if (!this.playAtSpawnIfDead)
				{
					return;
				}
				base.TargetTransform.position = this.spawn.transform.position;
			}
			foreach (ParticleSystem particleSystem in this.particleSystems)
			{
				particleSystem.Stop();
				if (this.clearParticles)
				{
					particleSystem.Clear();
				}
				particleSystem.Play();
			}
			return;
		}
		foreach (ParticleSystem particleSystem2 in this.particleSystems)
		{
			particleSystem2.Stop();
			if (this.clearParticles)
			{
				particleSystem2.Clear();
			}
		}
	}

	// Token: 0x0400050B RID: 1291
	public NPCSpawn spawn;

	// Token: 0x0400050C RID: 1292
	public bool clearParticles;

	// Token: 0x0400050D RID: 1293
	public bool playAtSpawnIfDead;

	// Token: 0x0400050E RID: 1294
	private ParticleSystem[] particleSystems;
}
