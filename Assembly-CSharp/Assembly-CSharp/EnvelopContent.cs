using System;
using UnityEngine;

// Token: 0x020001C9 RID: 457
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/Interaction/Envelop Content")]
public class EnvelopContent : MonoBehaviour
{
	// Token: 0x060007C4 RID: 1988 RVA: 0x00026914 File Offset: 0x00024B14
	private void Start()
	{
		this.mStarted = true;
		this.Execute();
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00026923 File Offset: 0x00024B23
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.Execute();
		}
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00026934 File Offset: 0x00024B34
	[ContextMenu("Execute")]
	public void Execute()
	{
		if (this.targetRoot == base.transform)
		{
			Debug.LogError("Target Root object cannot be the same object that has Envelop Content. Make it a sibling instead.", this);
			return;
		}
		if (NGUITools.IsChild(this.targetRoot, base.transform))
		{
			Debug.LogError("Target Root object should not be a parent of Envelop Content. Make it a sibling instead.", this);
			return;
		}
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform.parent, this.targetRoot, !this.ignoreDisabled, true);
		float num = bounds.min.x + (float)this.padLeft;
		float num2 = bounds.min.y + (float)this.padBottom;
		float num3 = bounds.max.x + (float)this.padRight;
		float num4 = bounds.max.y + (float)this.padTop;
		base.GetComponent<UIWidget>().SetRect(num, num2, num3 - num, num4 - num2);
		base.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
		NGUITools.UpdateWidgetCollider(base.gameObject);
	}

	// Token: 0x04000694 RID: 1684
	public Transform targetRoot;

	// Token: 0x04000695 RID: 1685
	public int padLeft;

	// Token: 0x04000696 RID: 1686
	public int padRight;

	// Token: 0x04000697 RID: 1687
	public int padBottom;

	// Token: 0x04000698 RID: 1688
	public int padTop;

	// Token: 0x04000699 RID: 1689
	public bool ignoreDisabled = true;

	// Token: 0x0400069A RID: 1690
	private bool mStarted;
}
