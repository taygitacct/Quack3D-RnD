using System;
using UnityEngine;

// Token: 0x02000185 RID: 389
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Play Particle")]
public class MachineStatePlayParticle : MachineState
{
	// Token: 0x0600061A RID: 1562 RVA: 0x0001C0C9 File Offset: 0x0001A2C9
	private void Start()
	{
		this.particleSystems = base.TargetTransform.GetComponentsInChildren<ParticleSystem>();
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateUpdate(this.InteractiveObject.State);
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x0001C104 File Offset: 0x0001A304
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0001C120 File Offset: 0x0001A320
	private void OnMachineStateUpdate(byte state)
	{
		if (state == this.State)
		{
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

	// Token: 0x04000509 RID: 1289
	public bool clearParticles;

	// Token: 0x0400050A RID: 1290
	private ParticleSystem[] particleSystems;
}
