using System;
using UnityEngine;

// Token: 0x0200016D RID: 365
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Play Particle")]
public class MachineActivePlayParticle : MachineActive
{
	// Token: 0x06000579 RID: 1401 RVA: 0x0001889B File Offset: 0x00016A9B
	private void Start()
	{
		this.particleSystems = base.TargetTransform.GetComponentsInChildren<ParticleSystem>();
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
		this.OnMachineActiveUpdate(this.InteractiveObject.IsActive);
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x000188D8 File Offset: 0x00016AD8
	private void OnMachineActiveUpdate(bool active)
	{
		if (active)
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

	// Token: 0x0600057B RID: 1403 RVA: 0x00018949 File Offset: 0x00016B49
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x0400049B RID: 1179
	public bool clearParticles;

	// Token: 0x0400049C RID: 1180
	private ParticleSystem[] particleSystems;
}
