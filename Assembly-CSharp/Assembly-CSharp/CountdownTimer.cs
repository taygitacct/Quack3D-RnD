using System;
using UnityEngine;

// Token: 0x020006F9 RID: 1785
public class CountdownTimer : MonoBehaviour
{
	// Token: 0x060033FA RID: 13306 RVA: 0x0016C8CF File Offset: 0x0016AACF
	private void Start()
	{
		base.InvokeRepeating("UpdateText", 0f, this.TickDelay);
	}

	// Token: 0x060033FB RID: 13307 RVA: 0x0016C8E8 File Offset: 0x0016AAE8
	private void UpdateText()
	{
		TimeSpan timeSpan = this.endTime - GameTime.ServerTime;
		this.label.text = "";
		if (timeSpan.Days > 0)
		{
			UILabel uilabel = this.label;
			uilabel.text = uilabel.text + timeSpan.Days.ToString() + "d ";
		}
		UILabel uilabel2 = this.label;
		uilabel2.text = string.Concat(new string[]
		{
			uilabel2.text,
			timeSpan.Hours.ToString(),
			"h ",
			timeSpan.Minutes.ToString(),
			"m ",
			timeSpan.Seconds.ToString(),
			"s"
		});
	}

	// Token: 0x060033FC RID: 13308 RVA: 0x0016C9BC File Offset: 0x0016ABBC
	public void SetTime(float seconds)
	{
		this.endTime = DateTime.UtcNow.AddSeconds((double)seconds);
		this.UpdateText();
	}

	// Token: 0x060033FD RID: 13309 RVA: 0x0016C9E4 File Offset: 0x0016ABE4
	public void SetTime(DateTime endUTCTime)
	{
		this.endTime = endUTCTime;
	}

	// Token: 0x040031CB RID: 12747
	public float TickDelay;

	// Token: 0x040031CC RID: 12748
	public UILabel label;

	// Token: 0x040031CD RID: 12749
	private DateTime endTime;
}
