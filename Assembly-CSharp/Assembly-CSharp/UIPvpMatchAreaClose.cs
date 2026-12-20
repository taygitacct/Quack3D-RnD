using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000769 RID: 1897
public class UIPvpMatchAreaClose : MonoBehaviour
{
	// Token: 0x06003717 RID: 14103 RVA: 0x00181B80 File Offset: 0x0017FD80
	public void Update()
	{
		float f = GameTime.realtimeSinceServerStartup - this.timeStampServer;
		int num = Mathf.Clamp(90 - Mathf.FloorToInt(f), 0, 90);
		string text = TimeSpan.FromSeconds((double)num).ToString("ss");
		if (text[0] == '0')
		{
			text = text.Remove(0, 1);
		}
		this.label.text = "Area Closing in\n";
		UILabel uilabel = this.label;
		uilabel.text = uilabel.text + text + " ";
		UILabel uilabel2 = this.label;
		uilabel2.text += ((num != 1) ? "seconds" : "second");
		if (num <= 10 && this.label.alpha == 0f)
		{
			base.StartCoroutine(this.ShowTime());
		}
	}

	// Token: 0x06003718 RID: 14104 RVA: 0x00181C4B File Offset: 0x0017FE4B
	public void OnDisable()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x06003719 RID: 14105 RVA: 0x00181C53 File Offset: 0x0017FE53
	public void Init(float timeStampServer)
	{
		this.label.alpha = 0f;
		this.timeStampServer = timeStampServer;
	}

	// Token: 0x0600371A RID: 14106 RVA: 0x00181C6C File Offset: 0x0017FE6C
	private IEnumerator ShowTime()
	{
		for (;;)
		{
			this.label.alpha += Time.deltaTime * 2f;
			if (this.label.alpha >= 1f)
			{
				break;
			}
			yield return null;
		}
		this.label.alpha = 1f;
		yield break;
	}

	// Token: 0x040034F6 RID: 13558
	private const int AreaCloseTime = 90;

	// Token: 0x040034F7 RID: 13559
	private const float AlphaTime = 2f;

	// Token: 0x040034F8 RID: 13560
	private const string TimePrefix = "Area Closing in\n";

	// Token: 0x040034F9 RID: 13561
	[SerializeField]
	private UILabel label;

	// Token: 0x040034FA RID: 13562
	private float timeStampServer;
}
