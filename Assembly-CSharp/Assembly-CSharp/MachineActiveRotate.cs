using System;
using UnityEngine;

// Token: 0x02000171 RID: 369
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Rotate")]
public class MachineActiveRotate : MachineActiveNonStatic, ITimedListener
{
	// Token: 0x17000048 RID: 72
	// (get) Token: 0x06000588 RID: 1416 RVA: 0x00018C9A File Offset: 0x00016E9A
	public float LastServerTimestamp
	{
		get
		{
			return this.lastServerTimeStamp;
		}
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x00018CA2 File Offset: 0x00016EA2
	private void Start()
	{
		if (this.InteractiveObject is ClientTrigger)
		{
			this.Init();
			this.SetTransformation();
			this.Interpolate(this.InteractiveObject.IsActive);
		}
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x00018CCE File Offset: 0x00016ECE
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x00018CE7 File Offset: 0x00016EE7
	private void Update()
	{
		if (this.update)
		{
			this.ApplyAction();
		}
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x00018CF7 File Offset: 0x00016EF7
	public void Init()
	{
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x00018D10 File Offset: 0x00016F10
	public void SyncToServer(bool last)
	{
		this.SetTransformation();
		this.Interpolate(this.InteractiveObject.IsActive);
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x00018D29 File Offset: 0x00016F29
	private void OnMachineActiveUpdate(bool active)
	{
		this.SetTransformation();
		this.Interpolate(active);
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x00018D38 File Offset: 0x00016F38
	private void SetTransformation()
	{
		this.current = base.TargetTransform.localEulerAngles;
		this.NormalizeRotation();
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x00018D54 File Offset: 0x00016F54
	private void Interpolate(bool active)
	{
		if (active)
		{
			if (this.InteractiveObject is BaseMachine)
			{
				float d = GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp;
				this.current += this.Rotation * d;
				this.NormalizeRotation();
				this.ApplyRotation();
			}
			this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
			this.update = true;
			return;
		}
		this.update = false;
	}

	// Token: 0x06000591 RID: 1425 RVA: 0x00018DC4 File Offset: 0x00016FC4
	private void NormalizeRotation()
	{
		this.current.x = this.current.x % 360f;
		this.current.y = this.current.y % 360f;
		this.current.z = this.current.z % 360f;
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x00018E28 File Offset: 0x00017028
	private void ApplyAction()
	{
		this.current += this.Rotation * (GameTime.realtimeSinceServerStartup - this.lastServerTimeStamp);
		this.lastServerTimeStamp = GameTime.realtimeSinceServerStartup;
		this.NormalizeRotation();
		this.ApplyRotation();
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00018E74 File Offset: 0x00017074
	private void ApplyRotation()
	{
		base.TargetTransform.localEulerAngles = this.current;
	}

	// Token: 0x040004A3 RID: 1187
	public Vector3 Rotation;

	// Token: 0x040004A4 RID: 1188
	private Vector3 current;
}
