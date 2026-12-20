using System;
using UnityEngine;

namespace Assets.Scripts.UI
{
	// Token: 0x020007B3 RID: 1971
	public class PtrWatermark : MonoBehaviour
	{
		// Token: 0x0600382D RID: 14381 RVA: 0x00184F23 File Offset: 0x00183123
		public void Init(int buildNumber)
		{
			this.buildLabel.text = "PTRb" + buildNumber.ToString();
			this.platformLabel.text = Platform.GetPlatformName();
		}

		// Token: 0x0400365F RID: 13919
		public UILabel buildLabel;

		// Token: 0x04003660 RID: 13920
		public UILabel platformLabel;
	}
}
