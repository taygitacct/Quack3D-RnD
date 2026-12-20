using System;
using UnityEngine;

// Token: 0x0200016E RID: 366
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Play Particle On NPC")]
public class MachineActivePlayParticleOnNPC : MachineActive
{
	// Token: 0x0600057D RID: 1405 RVA: 0x0001896A File Offset: 0x00016B6A
	private void Start()
	{
		this.particleSystems = base.TargetTransform.GetComponentsInChildren<ParticleSystem>();
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
		this.OnMachineActiveUpdate(this.InteractiveObject.IsActive);
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x000189A8 File Offset: 0x00016BA8
	private void OnMachineActiveUpdate(bool active)
	{
		if (active)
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

	// Token: 0x0600057F RID: 1407 RVA: 0x00018A7A File Offset: 0x00016C7A
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x0400049D RID: 1181
	public NPCSpawn spawn;

	// Token: 0x0400049E RID: 1182
	public bool clearParticles;

	// Token: 0x0400049F RID: 1183
	public bool playAtSpawnIfDead;

	// Token: 0x040004A0 RID: 1184
	private ParticleSystem[] particleSystems;
}
