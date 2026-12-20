using System;
using UnityEngine;

// Token: 0x0200023C RID: 572
public class NGUIAnchorToParent : MonoBehaviour
{
	// Token: 0x06000FB4 RID: 4020 RVA: 0x0005C8CC File Offset: 0x0005AACC
	private void Start()
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		this.widget.SetAnchor(uiroot.transform);
		string str = "root transform = ";
		Transform transform = uiroot.transform;
		Debug.Log(str + ((transform != null) ? transform.ToString() : null));
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x0005C917 File Offset: 0x0005AB17
	private void Update()
	{
	}

	// Token: 0x04000B80 RID: 2944
	public UIWidget widget;
}
