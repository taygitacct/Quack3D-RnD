using System;
using UnityEngine;

// Token: 0x02000780 RID: 1920
public class UIReportSelection : MonoBehaviour
{
	// Token: 0x06003789 RID: 14217 RVA: 0x00183646 File Offset: 0x00181846
	private void Start()
	{
	}

	// Token: 0x0600378A RID: 14218 RVA: 0x00183648 File Offset: 0x00181848
	private void Update()
	{
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x0018364C File Offset: 0x0018184C
	public void SetColor(Color c)
	{
		UIButton component = base.gameObject.GetComponent<UIButton>();
		if (component != null)
		{
			component.defaultColor = c;
		}
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x00183675 File Offset: 0x00181875
	public void ToggleSelect()
	{
		this.bitSelect = !this.bitSelect;
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x00183686 File Offset: 0x00181886
	public void OnClick()
	{
		this.uiParent.OnSelectedItem(this);
	}

	// Token: 0x0400359E RID: 13726
	public UILabel label;

	// Token: 0x0400359F RID: 13727
	public UICharReport uiParent;

	// Token: 0x040035A0 RID: 13728
	public bool bitSelect;
}
