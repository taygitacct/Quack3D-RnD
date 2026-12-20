using System;
using UnityEngine;

// Token: 0x02000297 RID: 663
public class DeviceSupport : MonoBehaviour
{
	// Token: 0x06001316 RID: 4886 RVA: 0x0006FE1F File Offset: 0x0006E01F
	private void Awake()
	{
		if (this.targetDeviceType == SystemInfo.deviceType)
		{
			base.gameObject.SetActive(true);
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x04000DFB RID: 3579
	public DeviceType targetDeviceType;
}
