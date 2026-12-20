using System;
using UnityEngine;

// Token: 0x020000C3 RID: 195
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Tutorial")]
public class CTATutorial : CTAAsync
{
	// Token: 0x0600036C RID: 876 RVA: 0x00012B8F File Offset: 0x00010D8F
	private void FinalExecute()
	{
		if (!UITutorialPopup.Show(this.Tutorial, delegate(bool callback)
		{
			base.OnComplete();
		}, -1f))
		{
			TutorialSequenceManager.Show(this.Tutorial, new Action(base.OnComplete));
		}
	}

	// Token: 0x0600036D RID: 877 RVA: 0x00012BC7 File Offset: 0x00010DC7
	protected override void OnExecute()
	{
		if (this.delay > 0f)
		{
			base.Invoke("FinalExecute", this.delay);
			return;
		}
		this.FinalExecute();
	}

	// Token: 0x040002E3 RID: 739
	public Tutorial Tutorial;

	// Token: 0x040002E4 RID: 740
	public float delay;
}
