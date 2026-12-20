using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class GridAnchor : UIWidgetContainer
{
	// Token: 0x06000249 RID: 585 RVA: 0x0000F6DC File Offset: 0x0000D8DC
	private void OnValidate()
	{
		if (this.grid != null)
		{
			UIGrid uigrid = this.grid;
			uigrid.onReposition = (UIGrid.OnReposition)Delegate.Remove(uigrid.onReposition, new UIGrid.OnReposition(this.OnReposition));
			UIGrid uigrid2 = this.grid;
			uigrid2.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid2.onReposition, new UIGrid.OnReposition(this.OnReposition));
		}
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000F748 File Offset: 0x0000D948
	private void Awake()
	{
		UIGrid uigrid = this.grid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Remove(uigrid.onReposition, new UIGrid.OnReposition(this.OnReposition));
		UIGrid uigrid2 = this.grid;
		uigrid2.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid2.onReposition, new UIGrid.OnReposition(this.OnReposition));
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000F7A3 File Offset: 0x0000D9A3
	private void OnDestroy()
	{
		UIGrid uigrid = this.grid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Remove(uigrid.onReposition, new UIGrid.OnReposition(this.OnReposition));
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000F7CC File Offset: 0x0000D9CC
	private void OnReposition()
	{
		List<Transform> childList = this.grid.GetChildList();
		if (childList.Count == 0)
		{
			base.transform.position = this.grid.transform.position;
			return;
		}
		Transform transform = childList.Last<Transform>();
		float y = NGUIMath.CalculateAbsoluteWidgetBounds(transform).size.y;
		if (childList.Count >= this.GridSpacingThreshold)
		{
			base.transform.position = transform.transform.position + Vector3.down * this.UpDownOffset * y;
			UISprite uisprite = this.divider;
			if (uisprite == null)
			{
				return;
			}
			uisprite.gameObject.SetActive(true);
			return;
		}
		else
		{
			base.transform.position = transform.transform.position + Vector3.down * y;
			UISprite uisprite2 = this.divider;
			if (uisprite2 == null)
			{
				return;
			}
			uisprite2.gameObject.SetActive(false);
			return;
		}
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000F8B6 File Offset: 0x0000DAB6
	private void Update()
	{
	}

	// Token: 0x040001BD RID: 445
	public UIGrid grid;

	// Token: 0x040001BE RID: 446
	public UISprite divider;

	// Token: 0x040001BF RID: 447
	public int GridSpacingThreshold;

	// Token: 0x040001C0 RID: 448
	public float UpDownOffset;
}
