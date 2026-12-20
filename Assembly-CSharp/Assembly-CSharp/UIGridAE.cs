using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005F5 RID: 1525
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGridAE : MonoBehaviour
{
	// Token: 0x06002653 RID: 9811 RVA: 0x000E1789 File Offset: 0x000DF989
	private void Start()
	{
		this.mStarted = true;
		this.Reposition();
	}

	// Token: 0x06002654 RID: 9812 RVA: 0x000E1798 File Offset: 0x000DF998
	private void Update()
	{
		if (this.repositionNow)
		{
			this.repositionNow = false;
			this.Reposition();
		}
	}

	// Token: 0x06002655 RID: 9813 RVA: 0x000E17AF File Offset: 0x000DF9AF
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x06002656 RID: 9814 RVA: 0x000E17C4 File Offset: 0x000DF9C4
	public void Reposition()
	{
		if (!this.mStarted)
		{
			this.repositionNow = true;
			return;
		}
		Transform transform = base.transform;
		int num = 0;
		int num2 = 0;
		int num3 = this.invertX ? -1 : 1;
		int num4 = this.invertY ? 1 : -1;
		if (this.sorted)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child)
				{
					list.Add(child);
				}
			}
			list.Sort(new Comparison<Transform>(UIGridAE.SortByName));
			int j = 0;
			int count = list.Count;
			while (j < count)
			{
				Transform transform2 = list[j];
				if (NGUITools.GetActive(transform2.gameObject) || !this.hideInactive)
				{
					float z = transform2.localPosition.z;
					transform2.localPosition = ((this.arrangement == UIGridAE.Arrangement.Horizontal) ? new Vector3((float)num3 * this.cellWidth * (float)num, (float)num4 * this.cellHeight * (float)num2, z) : new Vector3((float)num3 * this.cellWidth * (float)num2, (float)num4 * this.cellHeight * (float)num, z));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
				j++;
			}
		}
		else
		{
			for (int k = 0; k < transform.childCount; k++)
			{
				Transform child2 = transform.GetChild(k);
				if (NGUITools.GetActive(child2.gameObject) || !this.hideInactive)
				{
					float z2 = child2.localPosition.z;
					child2.localPosition = ((this.arrangement == UIGridAE.Arrangement.Horizontal) ? new Vector3((float)num3 * this.cellWidth * (float)num, (float)num4 * this.cellHeight * (float)num2, z2) : new Vector3((float)num3 * this.cellWidth * (float)num2, (float)num4 * this.cellHeight * (float)num, z2));
					if (++num >= this.maxPerLine && this.maxPerLine > 0)
					{
						num = 0;
						num2++;
					}
				}
			}
		}
		UIScrollView uiscrollView = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		if (uiscrollView != null)
		{
			uiscrollView.UpdateScrollbars(true);
		}
	}

	// Token: 0x0400242F RID: 9263
	public bool invertX;

	// Token: 0x04002430 RID: 9264
	public bool invertY;

	// Token: 0x04002431 RID: 9265
	public UIGridAE.Arrangement arrangement;

	// Token: 0x04002432 RID: 9266
	public int maxPerLine;

	// Token: 0x04002433 RID: 9267
	public float cellWidth = 200f;

	// Token: 0x04002434 RID: 9268
	public float cellHeight = 200f;

	// Token: 0x04002435 RID: 9269
	public bool repositionNow;

	// Token: 0x04002436 RID: 9270
	public bool sorted;

	// Token: 0x04002437 RID: 9271
	public bool hideInactive = true;

	// Token: 0x04002438 RID: 9272
	private bool mStarted;

	// Token: 0x02000BED RID: 3053
	public enum Arrangement
	{
		// Token: 0x040049A1 RID: 18849
		Horizontal,
		// Token: 0x040049A2 RID: 18850
		Vertical
	}
}
