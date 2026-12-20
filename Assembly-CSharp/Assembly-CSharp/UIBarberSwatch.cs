using System;
using UnityEngine;

// Token: 0x02000740 RID: 1856
public class UIBarberSwatch : MonoBehaviour
{
	// Token: 0x0600355D RID: 13661 RVA: 0x00175E79 File Offset: 0x00174079
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.Button.gameObject);
		uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.OnSwatchClicked));
	}

	// Token: 0x0600355E RID: 13662 RVA: 0x00175EAC File Offset: 0x001740AC
	public void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.Button.gameObject);
		uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Remove(uieventListener.onPress, new UIEventListener.BoolDelegate(this.OnSwatchClicked));
	}

	// Token: 0x0600355F RID: 13663 RVA: 0x00175EE0 File Offset: 0x001740E0
	private void OnSwatchClicked(GameObject go, bool isPressed)
	{
		if (!isPressed)
		{
			return;
		}
		if (this.color.ColorTypeID == ComColor.ColorType.Skin)
		{
			if (CharCreate.Instance != null)
			{
				CharCreate.Instance.ZoomCamera(false);
			}
			this.ColorSpriteB.gameObject.SetActive(true);
			UICharCustomize.Instance.SetColor(StylesUtil.ParseColor(this.color.HexValue1), new Color?(StylesUtil.ParseColor(this.color.HexValue2)));
		}
		else
		{
			if (CharCreate.Instance != null)
			{
				CharCreate.Instance.ZoomCamera(true);
			}
			this.ColorSpriteB.gameObject.SetActive(false);
			UICharCustomize.Instance.SetColor(StylesUtil.ParseColor(this.color.HexValue1), null);
		}
		this.Select();
	}

	// Token: 0x06003560 RID: 13664 RVA: 0x00175FAB File Offset: 0x001741AB
	public void Select()
	{
		if (UIBarberSwatch.HighlightedSprite != null)
		{
			UIBarberSwatch.HighlightedSprite.gameObject.SetActive(false);
		}
		UIBarberSwatch.HighlightedSprite = this.Highlight;
		this.Highlight.gameObject.SetActive(true);
	}

	// Token: 0x06003561 RID: 13665 RVA: 0x00175FE8 File Offset: 0x001741E8
	public void Init(ComColor color)
	{
		this.color = color;
		this.Highlight.gameObject.SetActive(false);
		if (color.ColorTypeID == ComColor.ColorType.Skin)
		{
			this.ColorSpriteA.color = StylesUtil.ParseColor(color.HexValue1);
			this.ColorSpriteB.color = StylesUtil.ParseColor(color.HexValue2);
			this.ColorSpriteB.gameObject.SetActive(true);
			return;
		}
		this.ColorSpriteA.color = StylesUtil.ParseColor(color.HexValue1);
		this.ColorSpriteB.gameObject.SetActive(false);
	}

	// Token: 0x0400332F RID: 13103
	public static UISprite HighlightedSprite;

	// Token: 0x04003330 RID: 13104
	public UIButton Button;

	// Token: 0x04003331 RID: 13105
	public UISprite ColorSpriteA;

	// Token: 0x04003332 RID: 13106
	public UISprite ColorSpriteB;

	// Token: 0x04003333 RID: 13107
	public UISprite Highlight;

	// Token: 0x04003334 RID: 13108
	private ComColor color;
}
