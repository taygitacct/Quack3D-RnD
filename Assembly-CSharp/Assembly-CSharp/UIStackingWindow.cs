using System;

// Token: 0x020006D5 RID: 1749
public class UIStackingWindow : UIWindow
{
	// Token: 0x060032FC RID: 13052 RVA: 0x00167C7F File Offset: 0x00165E7F
	protected override void Init()
	{
		UIWindow.HideCurrentWindow();
		base.Init();
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x00167C8C File Offset: 0x00165E8C
	public virtual void Back()
	{
		base.Close();
		UIWindow.ShowLastWindow();
	}

	// Token: 0x060032FE RID: 13054 RVA: 0x00167C99 File Offset: 0x00165E99
	public override void Close()
	{
		UIWindow.ClearWindows();
	}
}
