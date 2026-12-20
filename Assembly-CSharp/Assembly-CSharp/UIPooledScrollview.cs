using System;
using UnityEngine;

// Token: 0x020006BD RID: 1725
[RequireComponent(typeof(UIPanel))]
public class UIPooledScrollview : MonoBehaviour
{
	// Token: 0x060031B4 RID: 12724 RVA: 0x0015D920 File Offset: 0x0015BB20
	public void Init(Action<int> onGetNewSelection, int poolSize)
	{
		this.TemplateGO.SetActive(false);
		this.poolSize = poolSize;
		this.onGetNewSelection = onGetNewSelection;
		this.mainPanel = base.GetComponent<UIPanel>();
		GameObject gameObject = new GameObject("ScrollViewRoot");
		gameObject.layer = Layers.NGUI;
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		this.scrollView = gameObject.AddComponent<UIScrollView>();
		this.scrollView.verticalScrollBar = this.ScrollBar;
		this.scrollView.movement = UIScrollView.Movement.Vertical;
		this.scrollView.panel.depth = this.mainPanel.depth + 1;
		this.scrollView.scrollWheelFactor = 1f;
		this.scrollView.disableDragIfFits = true;
		GameObject gameObject2 = new GameObject("PoolObjectRoot");
		gameObject2.layer = Layers.NGUI;
		gameObject2.transform.SetParent(base.transform);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localScale = Vector3.one;
		this.PoolRoot = gameObject2.transform;
		GameObject gameObject3 = new GameObject("Invisible Widget");
		gameObject3.layer = Layers.NGUI;
		gameObject3.transform.SetParent(gameObject.transform, false);
		gameObject3.transform.localScale = Vector3.one;
		this.emptyWidget = gameObject3.gameObject.AddComponent<UIWidget>();
		this.emptyWidget.pivot = UIWidget.Pivot.TopLeft;
		this.emptyWidget.autoResizeBoxCollider = true;
		this.emptyWidget.width = (int)this.mainPanel.width;
		this.emptyWidget.height = (int)this.mainPanel.height;
		this.scrollView.panel.SetRect(0f, 0f, this.mainPanel.width, this.mainPanel.height);
		this.emptyWidget.transform.position = this.scrollView.panel.worldCorners[1];
		this.scrollView.ResetPosition();
		this.ItemHeight = NGUIMath.CalculateAbsoluteWidgetBounds(this.TemplateGO.transform).size.y;
		this.ItemPixelHeight = NGUIMath.CalculateRelativeWidgetBounds(this.TemplateGO.transform).size.y;
		float num = this.ItemHeight / this.ItemPixelHeight;
		float height = this.mainPanel.height;
		this.ScrollViewHeight = height * num;
		this.UpdatePoolRootPosition();
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x0015DBB2 File Offset: 0x0015BDB2
	public void ResetScrollview()
	{
		this.scrollView.ResetPosition();
	}

	// Token: 0x060031B6 RID: 12726 RVA: 0x0015DBBF File Offset: 0x0015BDBF
	public void StartRefreshOnUpdate()
	{
		this.GetNewSelectionRange();
		this.onUpdate = new Action(this.GetNewSelectionRange);
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x0015DBD9 File Offset: 0x0015BDD9
	public void MoveObjectToIndexLocation(GameObject go, int index)
	{
		go.transform.localPosition = new Vector3(go.transform.localPosition.x, -((float)index * this.ItemPixelHeight) + (float)this.itemOffset, 0f);
	}

	// Token: 0x060031B8 RID: 12728 RVA: 0x0015DC14 File Offset: 0x0015BE14
	public void UpdateWidgetSize(int itemCount, int itemOffset = 0)
	{
		this.itemOffset = itemOffset;
		this.emptyWidget.height = (int)(this.ItemPixelHeight * (float)itemCount) - itemOffset;
		if (this.IsContentSmallerThanScrollView())
		{
			this.scrollView.ResetPosition();
			return;
		}
		Vector3 vector = this.emptyWidget.worldCorners[0] - this.scrollView.panel.worldCorners[0];
		if (vector.y > 0f)
		{
			this.scrollView.MoveAbsolute(Vector3.down * vector.y);
		}
	}

	// Token: 0x060031B9 RID: 12729 RVA: 0x0015DCA8 File Offset: 0x0015BEA8
	public bool IsContentSmallerThanScrollView()
	{
		float num = this.ItemPixelHeight / this.ItemHeight;
		return (float)this.emptyWidget.height < this.ScrollViewHeight * num;
	}

	// Token: 0x060031BA RID: 12730 RVA: 0x0015DCDC File Offset: 0x0015BEDC
	public int GetCenterIndex()
	{
		ref Vector3 ptr = this.emptyWidget.worldCorners[1];
		Vector3 vector = this.mainPanel.worldCorners[1];
		float num = ptr.y - vector.y + this.ScrollViewHeight / 2f;
		float num2 = this.ItemHeight / this.ItemPixelHeight;
		return Mathf.FloorToInt((num + (float)this.itemOffset * num2) / this.ItemHeight);
	}

	// Token: 0x060031BB RID: 12731 RVA: 0x0015DD4C File Offset: 0x0015BF4C
	private void GetNewSelectionRange()
	{
		ref Vector3 ptr = this.emptyWidget.worldCorners[1];
		Vector3 vector = this.mainPanel.worldCorners[1];
		float num = ptr.y - vector.y + this.ScrollViewHeight / 2f;
		float num2 = this.ItemHeight / this.ItemPixelHeight;
		int num3 = Mathf.FloorToInt((num + (float)this.itemOffset * num2) / this.ItemHeight) - (this.poolSize / 2 - 1);
		if (num3 < 0)
		{
			num3 = 0;
		}
		Action<int> action = this.onGetNewSelection;
		if (action == null)
		{
			return;
		}
		action(num3);
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x0015DDDC File Offset: 0x0015BFDC
	private void UpdatePoolRootPosition()
	{
		if (this.PoolRoot != null)
		{
			this.PoolRoot.transform.position = new Vector3(this.PoolRoot.transform.position.x, this.emptyWidget.worldCorners[1].y, 0f);
		}
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x0015DE3C File Offset: 0x0015C03C
	private void Update()
	{
		this.UpdatePoolRootPosition();
		Action action = this.onUpdate;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x04002FA6 RID: 12198
	public GameObject TemplateGO;

	// Token: 0x04002FA7 RID: 12199
	public UIScrollBar ScrollBar;

	// Token: 0x04002FA8 RID: 12200
	[HideInInspector]
	public UIScrollView scrollView;

	// Token: 0x04002FA9 RID: 12201
	[HideInInspector]
	public Transform PoolRoot;

	// Token: 0x04002FAA RID: 12202
	private float ItemHeight;

	// Token: 0x04002FAB RID: 12203
	private float ItemPixelHeight;

	// Token: 0x04002FAC RID: 12204
	private float ScrollViewHeight;

	// Token: 0x04002FAD RID: 12205
	private int poolSize;

	// Token: 0x04002FAE RID: 12206
	private int itemOffset;

	// Token: 0x04002FAF RID: 12207
	private UIWidget emptyWidget;

	// Token: 0x04002FB0 RID: 12208
	private UIPanel mainPanel;

	// Token: 0x04002FB1 RID: 12209
	private Action<int> onGetNewSelection;

	// Token: 0x04002FB2 RID: 12210
	private Action onUpdate;
}
