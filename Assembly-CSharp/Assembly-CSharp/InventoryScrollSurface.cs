using System;
using UnityEngine;

// Token: 0x020005E2 RID: 1506
public class InventoryScrollSurface : MonoBehaviour
{
	// Token: 0x0600259E RID: 9630 RVA: 0x000DC79B File Offset: 0x000DA99B
	private void Start()
	{
		if (this.draggablePanel == null)
		{
			this.draggablePanel = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		}
	}

	// Token: 0x0600259F RID: 9631 RVA: 0x000DC7BC File Offset: 0x000DA9BC
	private void Update()
	{
	}

	// Token: 0x060025A0 RID: 9632 RVA: 0x000DC7BE File Offset: 0x000DA9BE
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x04002390 RID: 9104
	public UIScrollView draggablePanel;
}
