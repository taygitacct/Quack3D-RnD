using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200017E RID: 382
[AddComponentMenu("Interactivity/Machine Listeners/Machine State LineRenderer Width Over Time")]
public class MachineStateLineRendererWidthOverTime : MachineStateNonStatic
{
	// Token: 0x060005EA RID: 1514 RVA: 0x0001B540 File Offset: 0x00019740
	private void Start()
	{
		this.lineRenderer = base.TargetTransform.GetComponent<LineRenderer>();
		this.StartWidth = this.lineRenderer.widthMultiplier;
		this.InteractiveObject.ActiveUpdated += this.OnMachineStateUpdate;
		this.OnMachineInitialized(this.InteractiveObject.IsActive);
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x0001B597 File Offset: 0x00019797
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x0001B5B0 File Offset: 0x000197B0
	private void OnMachineInitialized(bool active)
	{
		if (active)
		{
			this.lineRenderer.widthMultiplier = this.TargetWidth;
			return;
		}
		this.lineRenderer.widthMultiplier = this.StartWidth;
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x0001B5D8 File Offset: 0x000197D8
	private void OnMachineStateUpdate(bool active)
	{
		if (active)
		{
			base.StartCoroutine(this.ChangeMultiplier(this.TargetWidth));
			return;
		}
		base.StartCoroutine(this.ChangeMultiplier(this.StartWidth));
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x0001B604 File Offset: 0x00019804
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

	// Token: 0x040004E9 RID: 1257
	public float TargetWidth;

	// Token: 0x040004EA RID: 1258
	public float TimeToMove;

	// Token: 0x040004EB RID: 1259
	private LineRenderer lineRenderer;

	// Token: 0x040004EC RID: 1260
	private float StartWidth;
}
