using System;
using UnityEngine;

// Token: 0x0200073F RID: 1855
public class UIBarberButton : MonoBehaviour
{
	// Token: 0x06003558 RID: 13656 RVA: 0x00175D48 File Offset: 0x00173F48
	public void SetButtonColor(Color color, Color? colorB = null)
	{
		this.ColorCircle.color = color;
		if (colorB != null)
		{
			this.ColorCircleB.color = colorB.Value;
			this.ColorCircleB.gameObject.SetActive(true);
			return;
		}
		if (this.ColorCircleB != null)
		{
			this.ColorCircleB.gameObject.SetActive(false);
		}
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x00175DAD File Offset: 0x00173FAD
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.Button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnButtonClicked));
	}

	// Token: 0x0600355A RID: 13658 RVA: 0x00175DE0 File Offset: 0x00173FE0
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.Button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnButtonClicked));
	}

	// Token: 0x0600355B RID: 13659 RVA: 0x00175E14 File Offset: 0x00174014
	private void OnButtonClicked(GameObject go)
	{
		if (!UICharCustomize.Instance.assetController.IsAssetLoadComplete)
		{
			return;
		}
		if (CharCreate.Instance != null)
		{
			if (this.Category == BarberCategory.Skin)
			{
				CharCreate.Instance.ZoomCamera(false);
			}
			else
			{
				CharCreate.Instance.ZoomCamera(true);
			}
		}
		UICharCustomize.Instance.SetCategory(this.Category);
	}

	// Token: 0x0400332A RID: 13098
	public UIButton Button;

	// Token: 0x0400332B RID: 13099
	public UISprite ColorCircle;

	// Token: 0x0400332C RID: 13100
	public UISprite ColorCircleB;

	// Token: 0x0400332D RID: 13101
	public UISprite Highlight;

	// Token: 0x0400332E RID: 13102
	public BarberCategory Category;
}
