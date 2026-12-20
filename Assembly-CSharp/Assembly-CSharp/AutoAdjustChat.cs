using System;
using UnityEngine;

// Token: 0x020005B7 RID: 1463
public class AutoAdjustChat : MonoBehaviour
{
	// Token: 0x0600247C RID: 9340 RVA: 0x000D66CA File Offset: 0x000D48CA
	private void Start()
	{
		this.Resize();
	}

	// Token: 0x0600247D RID: 9341 RVA: 0x000D66D2 File Offset: 0x000D48D2
	private void OnEnable()
	{
		UIWidget chatWindowSpace = this.ChatWindowSpace;
		chatWindowSpace.onChange = (UIWidget.OnDimensionsChanged)Delegate.Combine(chatWindowSpace.onChange, new UIWidget.OnDimensionsChanged(this.OnChatSpaceChanged));
	}

	// Token: 0x0600247E RID: 9342 RVA: 0x000D66FB File Offset: 0x000D48FB
	private void OnChatSpaceChanged()
	{
		this.Resize();
	}

	// Token: 0x0600247F RID: 9343 RVA: 0x000D6703 File Offset: 0x000D4903
	public void OnDisable()
	{
		UIWidget chatWindowSpace = this.ChatWindowSpace;
		chatWindowSpace.onChange = (UIWidget.OnDimensionsChanged)Delegate.Remove(chatWindowSpace.onChange, new UIWidget.OnDimensionsChanged(this.OnChatSpaceChanged));
	}

	// Token: 0x06002480 RID: 9344 RVA: 0x000D672C File Offset: 0x000D492C
	public void Resize()
	{
		base.transform.position = this.ChatWindowSpace.transform.position;
		if (this.ChatWindowSpace.width < this.UIChatWindow.width)
		{
			base.transform.localPosition = new Vector2(base.transform.localPosition.x, base.transform.localPosition.y + 100f);
		}
	}

	// Token: 0x040022B8 RID: 8888
	public UIWidget ChatWindowSpace;

	// Token: 0x040022B9 RID: 8889
	public UIWidget UIChatWindow;
}
