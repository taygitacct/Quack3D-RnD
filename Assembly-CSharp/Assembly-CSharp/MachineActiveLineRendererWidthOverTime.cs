using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000166 RID: 358
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active LineRenderer Width Over Time")]
public class MachineActiveLineRendererWidthOverTime : MachineActive
{
	// Token: 0x06000546 RID: 1350 RVA: 0x00017C50 File Offset: 0x00015E50
	private void Start()
	{
		this.lineRenderer = base.TargetTransform.GetComponent<LineRenderer>();
		this.StartWidth = this.lineRenderer.widthMultiplier;
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
		this.OnMachineInitialized(this.InteractiveObject.IsActive);
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x00017CA7 File Offset: 0x00015EA7
	private void OnMachineActiveUpdate(bool active)
	{
		if (active)
		{
			base.StartCoroutine(this.ChangeMultiplier(this.TargetWidth));
			return;
		}
		base.StartCoroutine(this.ChangeMultiplier(this.StartWidth));
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x00017CD3 File Offset: 0x00015ED3
	private void OnMachineInitialized(bool active)
	{
		if (active)
		{
			this.lineRenderer.widthMultiplier = this.TargetWidth;
			return;
		}
		this.lineRenderer.widthMultiplier = this.StartWidth;
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00017CFB File Offset: 0x00015EFB
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x00017D14 File Offset: 0x00015F14
	private IEnumerator ChangeMultiplier(float targetMultiplier)
	{
		float timeElapsed = 0f;
		float currentMutlipler = this.lineRenderer.widthMultiplier;
		while (!Mathf.Approximately(this.lineRenderer.widthMultiplier, targetMultiplier))
		{
			timeElapsed += Time.deltaTime / this.TimeToMove;
			this.lineRenderer.widthMultiplier = Mathf.Lerp(currentMutlipler, targetMultiplier, timeElapsed);
			yield return null;
		}
		yield break;
	}

	// Token: 0x04000478 RID: 1144
	public float TargetWidth;

	// Token: 0x04000479 RID: 1145
	public float TimeToMove;

	// Token: 0x0400047A RID: 1146
	private LineRenderer lineRenderer;

	// Token: 0x0400047B RID: 1147
	private float StartWidth;
}
