using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200075D RID: 1885
public class UIMergeTimer : MonoBehaviour
{
	// Token: 0x0600369E RID: 13982 RVA: 0x0017F20C File Offset: 0x0017D40C
	public void Init(Merge ml)
	{
		this.TotalMinutes = ml.MergeMinutes;
		this.End = ml.TSComplete.Value;
		base.StartCoroutine(this.ProgressRoutine());
	}

	// Token: 0x0600369F RID: 13983 RVA: 0x0017F246 File Offset: 0x0017D446
	private IEnumerator ProgressRoutine()
	{
		TimeSpan ts = this.End - GameTime.ServerTime;
		while (ts.TotalSeconds > 0.0 && this.TotalMinutes != 0f)
		{
			ts = this.End - GameTime.ServerTime;
			this.Slider.value = (float)(((double)this.TotalMinutes - ts.TotalMinutes) / (double)this.TotalMinutes);
			this.TimeLabel.text = string.Concat(new string[]
			{
				ts.Days.ToString(),
				"d ",
				ts.Hours.ToString(),
				"h ",
				ts.Minutes.ToString(),
				"m ",
				ts.Seconds.ToString(),
				"s"
			});
			yield return null;
		}
		this.TimeLabel.text = "COMPLETE";
		this.Slider.value = 1f;
		yield break;
	}

	// Token: 0x04003487 RID: 13447
	public float TotalMinutes;

	// Token: 0x04003488 RID: 13448
	public DateTime End;

	// Token: 0x04003489 RID: 13449
	public UISlider Slider;

	// Token: 0x0400348A RID: 13450
	public UILabel TimeLabel;
}
