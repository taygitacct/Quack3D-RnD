using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001E0 RID: 480
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	// Token: 0x17000078 RID: 120
	// (set) Token: 0x06000886 RID: 2182 RVA: 0x0002ADAA File Offset: 0x00028FAA
	public bool repositionNow
	{
		set
		{
			if (value)
			{
				this.mReposition = true;
				base.enabled = true;
			}
		}
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0002ADC0 File Offset: 0x00028FC0
	public List<Transform> GetChildList()
	{
		Transform transform = base.transform;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if ((!this.hideInactive || (child && child.gameObject.activeSelf)) && !UIDragDropItem.IsDragged(child.gameObject))
			{
				list.Add(child);
			}
		}
		if (this.sorting != UIGrid.Sorting.None && this.arrangement != UIGrid.Arrangement.CellSnap)
		{
			if (this.sorting == UIGrid.Sorting.Alphabetic)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortByName));
			}
			else if (this.sorting == UIGrid.Sorting.Horizontal)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortHorizontal));
			}
			else if (this.sorting == UIGrid.Sorting.Vertical)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortVertical));
			}
			else if (this.onCustomSort != null)
			{
				list.Sort(this.onCustomSort);
			}
			else
			{
				this.Sort(list);
			}
		}
		return list;
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0002AEAC File Offset: 0x000290AC
	public Transform GetChild(int index)
	{
		List<Transform> childList = this.GetChildList();
		if (index >= childList.Count)
		{
			return null;
		}
		return childList[index];
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0002AED2 File Offset: 0x000290D2
	public int GetIndex(Transform trans)
	{
		return this.GetChildList().IndexOf(trans);
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0002AEE0 File Offset: 0x000290E0
	[Obsolete("Use gameObject.AddChild or transform.parent = gridTransform")]
	public void AddChild(Transform trans)
	{
		if (trans != null)
		{
			trans.parent = base.transform;
			this.ResetPosition(this.GetChildList());
		}
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0002AF03 File Offset: 0x00029103
	[Obsolete("Use gameObject.AddChild or transform.parent = gridTransform")]
	public void AddChild(Transform trans, bool sort)
	{
		if (trans != null)
		{
			trans.parent = base.transform;
			this.ResetPosition(this.GetChildList());
		}
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x0002AF28 File Offset: 0x00029128
	public bool RemoveChild(Transform t)
	{
		List<Transform> childList = this.GetChildList();
		if (childList.Remove(t))
		{
			this.ResetPosition(childList);
			return true;
		}
		return false;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0002AF4F File Offset: 0x0002914F
	protected virtual void Init()
	{
		this.mInitDone = true;
		this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0002AF6C File Offset: 0x0002916C
	protected virtual void Start()
	{
		if (!this.mInitDone)
		{
			this.Init();
		}
		bool flag = this.animateSmoothly;
		this.animateSmoothly = false;
		this.Reposition();
		this.animateSmoothly = flag;
		base.enabled = false;
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x0002AFA9 File Offset: 0x000291A9
	protected virtual void Update()
	{
		this.Reposition();
		base.enabled = false;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0002AFB8 File Offset: 0x000291B8
	private void OnValidate()
	{
		if (!Application.isPlaying && NGUITools.GetActive(this))
		{
			this.Reposition();
		}
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0002AFCF File Offset: 0x000291CF
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0002AFE4 File Offset: 0x000291E4
	public static int SortHorizontal(Transform a, Transform b)
	{
		return a.localPosition.x.CompareTo(b.localPosition.x);
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0002B010 File Offset: 0x00029210
	public static int SortVertical(Transform a, Transform b)
	{
		return b.localPosition.y.CompareTo(a.localPosition.y);
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0002B03B File Offset: 0x0002923B
	protected virtual void Sort(List<Transform> list)
	{
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0002B040 File Offset: 0x00029240
	[ContextMenu("Execute")]
	public virtual void Reposition()
	{
		if (Application.isPlaying && !this.mInitDone && NGUITools.GetActive(base.gameObject))
		{
			this.Init();
		}
		if (this.sorted)
		{
			this.sorted = false;
			if (this.sorting == UIGrid.Sorting.None)
			{
				this.sorting = UIGrid.Sorting.Alphabetic;
			}
			NGUITools.SetDirty(this, "last change");
		}
		List<Transform> childList = this.GetChildList();
		this.ResetPosition(childList);
		if (this.keepWithinPanel)
		{
			this.ConstrainWithinPanel();
		}
		if (this.onReposition != null)
		{
			this.onReposition();
		}
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0002B0C8 File Offset: 0x000292C8
	public void ConstrainWithinPanel()
	{
		if (this.mPanel != null)
		{
			this.mPanel.ConstrainTargetToBounds(base.transform, true);
			UIScrollView component = this.mPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.UpdateScrollbars(true);
			}
		}
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0002B114 File Offset: 0x00029314
	protected virtual void ResetPosition(List<Transform> list)
	{
		this.mReposition = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			Transform transform = list[i];
			Vector3 vector = transform.localPosition;
			float z = vector.z;
			if (this.arrangement == UIGrid.Arrangement.CellSnap)
			{
				if (this.cellWidth > 0f)
				{
					vector.x = Mathf.Round(vector.x / this.cellWidth) * this.cellWidth;
				}
				if (this.cellHeight > 0f)
				{
					vector.y = Mathf.Round(vector.y / this.cellHeight) * this.cellHeight;
				}
			}
			else
			{
				vector = ((this.arrangement == UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z) : new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z));
			}
			if (this.animateSmoothly && Application.isPlaying && (this.pivot != UIWidget.Pivot.TopLeft || Vector3.SqrMagnitude(transform.localPosition - vector) >= 0.0001f))
			{
				SpringPosition springPosition = SpringPosition.Begin(transform.gameObject, vector, 15f);
				springPosition.updateScrollView = true;
				springPosition.ignoreTimeScale = true;
			}
			else
			{
				transform.localPosition = vector;
			}
			num3 = Mathf.Max(num3, num);
			num4 = Mathf.Max(num4, num2);
			if (++num >= this.maxPerLine && this.maxPerLine > 0)
			{
				num = 0;
				num2++;
			}
			i++;
		}
		if (this.pivot != UIWidget.Pivot.TopLeft)
		{
			Vector2 pivotOffset = NGUIMath.GetPivotOffset(this.pivot);
			float num5;
			float num6;
			if (this.arrangement == UIGrid.Arrangement.Horizontal)
			{
				num5 = Mathf.Lerp(0f, (float)num3 * this.cellWidth, pivotOffset.x);
				num6 = Mathf.Lerp((float)(-(float)num4) * this.cellHeight, 0f, pivotOffset.y);
			}
			else
			{
				num5 = Mathf.Lerp(0f, (float)num4 * this.cellWidth, pivotOffset.x);
				num6 = Mathf.Lerp((float)(-(float)num3) * this.cellHeight, 0f, pivotOffset.y);
			}
			foreach (Transform transform2 in list)
			{
				SpringPosition component = transform2.GetComponent<SpringPosition>();
				if (component != null)
				{
					component.enabled = false;
					SpringPosition springPosition2 = component;
					springPosition2.target.x = springPosition2.target.x - num5;
					SpringPosition springPosition3 = component;
					springPosition3.target.y = springPosition3.target.y - num6;
					component.enabled = true;
				}
				else
				{
					Vector3 localPosition = transform2.localPosition;
					localPosition.x -= num5;
					localPosition.y -= num6;
					transform2.localPosition = localPosition;
				}
			}
		}
	}

	// Token: 0x0400074C RID: 1868
	public UIGrid.Arrangement arrangement;

	// Token: 0x0400074D RID: 1869
	public UIGrid.Sorting sorting;

	// Token: 0x0400074E RID: 1870
	public UIWidget.Pivot pivot;

	// Token: 0x0400074F RID: 1871
	public int maxPerLine;

	// Token: 0x04000750 RID: 1872
	public float cellWidth = 200f;

	// Token: 0x04000751 RID: 1873
	public float cellHeight = 200f;

	// Token: 0x04000752 RID: 1874
	public bool animateSmoothly;

	// Token: 0x04000753 RID: 1875
	public bool hideInactive;

	// Token: 0x04000754 RID: 1876
	public bool keepWithinPanel;

	// Token: 0x04000755 RID: 1877
	public UIGrid.OnReposition onReposition;

	// Token: 0x04000756 RID: 1878
	public Comparison<Transform> onCustomSort;

	// Token: 0x04000757 RID: 1879
	[HideInInspector]
	[SerializeField]
	private bool sorted;

	// Token: 0x04000758 RID: 1880
	protected bool mReposition;

	// Token: 0x04000759 RID: 1881
	protected UIPanel mPanel;

	// Token: 0x0400075A RID: 1882
	protected bool mInitDone;

	// Token: 0x0200093A RID: 2362
	// (Invoke) Token: 0x06003EC2 RID: 16066
	public delegate void OnReposition();

	// Token: 0x0200093B RID: 2363
	[DoNotObfuscateNGUI]
	public enum Arrangement
	{
		// Token: 0x04003CB1 RID: 15537
		Horizontal,
		// Token: 0x04003CB2 RID: 15538
		Vertical,
		// Token: 0x04003CB3 RID: 15539
		CellSnap
	}

	// Token: 0x0200093C RID: 2364
	[DoNotObfuscateNGUI]
	public enum Sorting
	{
		// Token: 0x04003CB5 RID: 15541
		None,
		// Token: 0x04003CB6 RID: 15542
		Alphabetic,
		// Token: 0x04003CB7 RID: 15543
		Horizontal,
		// Token: 0x04003CB8 RID: 15544
		Vertical,
		// Token: 0x04003CB9 RID: 15545
		Custom
	}
}
