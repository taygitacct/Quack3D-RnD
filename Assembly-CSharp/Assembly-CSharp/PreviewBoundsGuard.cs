using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005FE RID: 1534
public sealed class PreviewBoundsGuard
{
	// Token: 0x060026CE RID: 9934 RVA: 0x000E50A4 File Offset: 0x000E32A4
	public void Tick(GameObject model)
	{
		if (model == null || Time.frameCount % 10 != 0)
		{
			return;
		}
		this.forced.RemoveAll((SkinnedMeshRenderer smr) => smr == null);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
		{
			if (!skinnedMeshRenderer.updateWhenOffscreen)
			{
				skinnedMeshRenderer.updateWhenOffscreen = true;
				this.forced.Add(skinnedMeshRenderer);
			}
		}
	}

	// Token: 0x060026CF RID: 9935 RVA: 0x000E5128 File Offset: 0x000E3328
	public void Release()
	{
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in this.forced)
		{
			if (skinnedMeshRenderer != null)
			{
				skinnedMeshRenderer.updateWhenOffscreen = false;
			}
		}
		this.forced.Clear();
	}

	// Token: 0x040024AF RID: 9391
	private readonly List<SkinnedMeshRenderer> forced = new List<SkinnedMeshRenderer>();
}
