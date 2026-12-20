using System;
using UnityEngine;

// Token: 0x0200066B RID: 1643
public class UIFriendJoin : UIWindow
{
	// Token: 0x06002C31 RID: 11313 RVA: 0x00118EC0 File Offset: 0x001170C0
	public static void Show(Action<string> callback)
	{
		if (UIFriendJoin.instance == null)
		{
			UIFriendJoin.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/EnterSummonCode"), UIManager.Instance.transform).GetComponent<UIFriendJoin>();
		}
		UIFriendJoin.instance.callback = callback;
		UIFriendJoin.instance.Init();
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x00118F12 File Offset: 0x00117112
	public void Start()
	{
		this.Init();
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x00118F1C File Offset: 0x0011711C
	protected override void Init()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnSummonJoin.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnJoinClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClose));
		this.input.isSelected = true;
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x00118F97 File Offset: 0x00117197
	public void OnJoinClicked(GameObject go)
	{
		if (this.input.value.Length == 0)
		{
			return;
		}
		if (this.callback != null)
		{
			this.callback(this.input.value.Trim(' '));
		}
		this.Destroy();
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x00118FD7 File Offset: 0x001171D7
	private void OnClose(GameObject go)
	{
		if (this.callback != null)
		{
			this.callback(null);
		}
		this.Destroy();
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x00118FF4 File Offset: 0x001171F4
	protected override void Destroy()
	{
		base.Destroy();
		UIEventListener uieventListener = UIEventListener.Get(this.btnSummonJoin.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnJoinClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClose));
	}

	// Token: 0x04002A19 RID: 10777
	private static UIFriendJoin instance;

	// Token: 0x04002A1A RID: 10778
	public UIButton btnClose;

	// Token: 0x04002A1B RID: 10779
	public UIButton btnSummonJoin;

	// Token: 0x04002A1C RID: 10780
	public UIInput input;

	// Token: 0x04002A1D RID: 10781
	public Action<string> callback;
}
