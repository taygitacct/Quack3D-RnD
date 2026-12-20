using System;
using TMPro;
using UnityEngine;

// Token: 0x020001AD RID: 429
public class TimeSyncCountDown : MonoBehaviour
{
	// Token: 0x06000727 RID: 1831 RVA: 0x0002311C File Offset: 0x0002131C
	private void OnEnable()
	{
		DateTime serverTime = GameTime.ServerTime;
		DateTime d = new DateTime(serverTime.Year, serverTime.Month, serverTime.Day);
		float num = (float)(serverTime - d).TotalSeconds % this.CycleTime;
		float eventTime = this.EventTime;
		this.timeElapsed = num;
		base.InvokeRepeating("CountDownFloat", 0f, 1f);
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00023188 File Offset: 0x00021388
	private void CountDownFloat()
	{
		if (this.timeElapsed < this.EventTime)
		{
			float num = this.EventTime - this.timeElapsed;
			this.CountDownTimer.text = ((int)(num / 60f)).ToString() + ":" + (((int)(num % 60f) >= 10) ? ((int)(num % 60f)).ToString() : ("0" + ((int)(num % 60f)).ToString()));
		}
		else if (this.timeElapsed >= this.EventTime && this.timeElapsed < this.CycleTime)
		{
			this.CountDownTimer.text = "--:--";
		}
		else
		{
			this.timeElapsed = 0f;
		}
		this.timeElapsed += 1f;
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x0002325B File Offset: 0x0002145B
	private void OnDisable()
	{
		base.CancelInvoke();
	}

	// Token: 0x040005EF RID: 1519
	public float EventTime;

	// Token: 0x040005F0 RID: 1520
	public float CycleTime;

	// Token: 0x040005F1 RID: 1521
	public TextMeshProUGUI CountDownTimer;

	// Token: 0x040005F2 RID: 1522
	private float timeElapsed;
}
