using System;
using UnityEngine;

// Token: 0x0200026A RID: 618
public class CapturePointMachine : PressureMachine
{
	// Token: 0x0600106A RID: 4202 RVA: 0x0005FE2C File Offset: 0x0005E02C
	public void Start()
	{
		this.capturePointUI = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("CapturePointIcon"));
		this.capturePointUI.transform.parent = base.gameObject.transform;
		this.capturePointUI.transform.position = new Vector3(this.capturePointUI.transform.position.x, this.capturePointUI.transform.position.y + 15f, this.capturePointUI.transform.position.z);
		this.capturePointUI.GetComponent<CapturePointUI>().setCapturePointIcon(this.capturePointID, this.passiveScoring);
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x0005FEE0 File Offset: 0x0005E0E0
	public void LateUpdate()
	{
		this.capturePointUI.transform.position = new Vector3(base.gameObject.transform.position.x, base.gameObject.transform.position.y + 8f, base.gameObject.transform.position.z);
		if (this.State > 0)
		{
			this.capturePointUI.SetActive(true);
			return;
		}
		this.capturePointUI.SetActive(false);
	}

	// Token: 0x04000C16 RID: 3094
	private GameObject capturePointUI;

	// Token: 0x04000C17 RID: 3095
	public int capturePointID;

	// Token: 0x04000C18 RID: 3096
	public float captureRate;

	// Token: 0x04000C19 RID: 3097
	public float decayRate;

	// Token: 0x04000C1A RID: 3098
	public int scoreValue;

	// Token: 0x04000C1B RID: 3099
	public bool passiveScoring;
}
