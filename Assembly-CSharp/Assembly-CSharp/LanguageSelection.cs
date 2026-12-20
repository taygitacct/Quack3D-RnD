using System;
using UnityEngine;

// Token: 0x020001CA RID: 458
[RequireComponent(typeof(UIPopupList))]
[AddComponentMenu("NGUI/Interaction/Language Selection")]
public class LanguageSelection : MonoBehaviour
{
	// Token: 0x060007C8 RID: 1992 RVA: 0x00026A2F File Offset: 0x00024C2F
	private void Awake()
	{
		this.mList = base.GetComponent<UIPopupList>();
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00026A3D File Offset: 0x00024C3D
	private void Start()
	{
		this.mStarted = true;
		this.Refresh();
		EventDelegate.Add(this.mList.onChange, delegate()
		{
			Localization.language = UIPopupList.current.value;
		});
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x00026A7C File Offset: 0x00024C7C
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.Refresh();
		}
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x00026A8C File Offset: 0x00024C8C
	public void Refresh()
	{
		if (this.mList != null && Localization.knownLanguages != null)
		{
			this.mList.Clear();
			int i = 0;
			int num = Localization.knownLanguages.Length;
			while (i < num)
			{
				this.mList.items.Add(Localization.knownLanguages[i]);
				i++;
			}
			this.mList.value = Localization.language;
		}
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00026AF4 File Offset: 0x00024CF4
	private void OnLocalize()
	{
		this.Refresh();
	}

	// Token: 0x0400069B RID: 1691
	private UIPopupList mList;

	// Token: 0x0400069C RID: 1692
	private bool mStarted;
}
