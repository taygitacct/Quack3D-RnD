using System;
using UnityEngine;

// Token: 0x020005C7 RID: 1479
public class DailyChestNotificationIcon : MonoBehaviour
{
	// Token: 0x06002514 RID: 9492 RVA: 0x000D9B59 File Offset: 0x000D7D59
	private void Start()
	{
		if (this.NotificationCirlce != null)
		{
			this.NotificationCirlce.SetActive(false);
		}
		base.InvokeRepeating("CheckDailyTimer", 0f, 2f);
	}

	// Token: 0x06002515 RID: 9493 RVA: 0x000D9B8C File Offset: 0x000D7D8C
	public bool CheckDailyTimer()
	{
		this.requiresOn = (Session.MyPlayerData.RewardDate < GameTime.ServerTime);
		if (this.NotificationCirlce != null)
		{
			this.NotificationCirlce.SetActive(this.requiresOn);
		}
		return this.requiresOn;
	}

	// Token: 0x0400231F RID: 8991
	public GameObject NotificationCirlce;

	// Token: 0x04002320 RID: 8992
	public bool requiresOn;
}
