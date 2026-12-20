using System;

// Token: 0x0200066E RID: 1646
public class UIFullscreenWindow : UIWindow
{
	// Token: 0x140000D7 RID: 215
	// (add) Token: 0x06002C46 RID: 11334 RVA: 0x001194D4 File Offset: 0x001176D4
	// (remove) Token: 0x06002C47 RID: 11335 RVA: 0x00119508 File Offset: 0x00117708
	public static event Action<bool> OnFullscreen;

	// Token: 0x06002C48 RID: 11336 RVA: 0x0011953B File Offset: 0x0011773B
	protected virtual void OnEnable()
	{
		if (UIFullscreenWindow.OnFullscreen != null)
		{
			UIFullscreenWindow.OnFullscreen(true);
		}
	}

	// Token: 0x06002C49 RID: 11337 RVA: 0x0011954F File Offset: 0x0011774F
	protected virtual void OnDisable()
	{
		if (UIFullscreenWindow.OnFullscreen != null)
		{
			UIFullscreenWindow.OnFullscreen(false);
		}
	}
}
