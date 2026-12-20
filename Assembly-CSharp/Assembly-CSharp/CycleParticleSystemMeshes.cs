using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.ParticleSystemJobs;

// Token: 0x020002AF RID: 687
[ExecuteInEditMode]
public class CycleParticleSystemMeshes : MonoBehaviour
{
	// Token: 0x0600150E RID: 5390 RVA: 0x0007FD68 File Offset: 0x0007DF68
	private void Awake()
	{
		this.ps = base.GetComponent<ParticleSystem>();
		this.psr = base.GetComponent<ParticleSystemRenderer>();
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x0007FD84 File Offset: 0x0007DF84
	private void OnParticleUpdateJobScheduled()
	{
		this.ps = base.GetComponent<ParticleSystem>();
		this.ps.AllocateMeshIndexAttribute();
		this.job.totalMeshes = ((this.psr != null && this.psr.meshCount >= 1) ? this.psr.meshCount : 1);
		this.job.cyclesPerSecond = ((this.cyclesPerSecond > 0) ? this.cyclesPerSecond : 1);
		this.handle = this.job.Schedule(this.ps, default(JobHandle));
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x0007FE1A File Offset: 0x0007E01A
	private void LateUpdate()
	{
		this.handle.Complete();
	}

	// Token: 0x04000F50 RID: 3920
	private ParticleSystem ps;

	// Token: 0x04000F51 RID: 3921
	private CycleParticleSystemMeshes.UpdateParticlesJob job;

	// Token: 0x04000F52 RID: 3922
	private ParticleSystemRenderer psr;

	// Token: 0x04000F53 RID: 3923
	private JobHandle handle;

	// Token: 0x04000F54 RID: 3924
	[Tooltip("Decides how many times each particle should loop through the listed meshes in the renderer per second. Whole numbers only.")]
	public int cyclesPerSecond = 1;

	// Token: 0x02000A74 RID: 2676
	[BurstCompile]
	private struct UpdateParticlesJob : IJobParticleSystem
	{
		// Token: 0x0600431A RID: 17178 RVA: 0x001B1160 File Offset: 0x001AF360
		public void Execute(ParticleSystemJobData psJob)
		{
			NativeArray<int> meshIndices = psJob.meshIndices;
			for (int i = 0; i < meshIndices.Length; i++)
			{
				meshIndices[i] = (int)math.floor((float)(this.totalMeshes * this.cyclesPerSecond) * (psJob.aliveTimePercent[i] * psJob.inverseStartLifetimes[i]) % (float)this.totalMeshes);
			}
		}

		// Token: 0x040041EF RID: 16879
		[global::ReadOnly]
		public int totalMeshes;

		// Token: 0x040041F0 RID: 16880
		[global::ReadOnly]
		public int cyclesPerSecond;
	}
}
