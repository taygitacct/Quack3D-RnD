using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006DE RID: 1758
public abstract class UIWindow : MonoBehaviour
{
	// Token: 0x140000E6 RID: 230
	// (add) Token: 0x06003339 RID: 13113 RVA: 0x00168D38 File Offset: 0x00166F38
	// (remove) Token: 0x0600333A RID: 13114 RVA: 0x00168D6C File Offset: 0x00166F6C
	public static event Action OnClearWindows;

	// Token: 0x0600333B RID: 13115 RVA: 0x00168D9F File Offset: 0x00166F9F
	protected virtual void Init()
	{
		ModalWindow.Clear();
		UIWindow.windows.Add(this);
		this.ChangeSize();
	}

	// Token: 0x0600333C RID: 13116 RVA: 0x00168DB8 File Offset: 0x00166FB8
	public void ChangeSize()
	{
		if (this.ScaledWidget != null)
		{
			float num = SettingsManager.MenuSize;
			this.ScaledWidget.transform.localScale = new Vector3(num, num, num);
		}
	}

	// Token: 0x0600333D RID: 13117 RVA: 0x00168DF6 File Offset: 0x00166FF6
	public virtual void Close()
	{
		Action onClearWindows = UIWindow.OnClearWindows;
		if (onClearWindows != null)
		{
			onClearWindows();
		}
		this.Destroy();
	}

	// Token: 0x0600333E RID: 13118 RVA: 0x00168E0E File Offset: 0x0016700E
	protected virtual void Destroy()
	{
		UIWindow.windows.Remove(this);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600333F RID: 13119 RVA: 0x00168E28 File Offset: 0x00167028
	public static void ClearWindows()
	{
		for (int i = UIWindow.windows.Count - 1; i >= 0; i--)
		{
			UIWindow.windows[i].Destroy();
		}
		if (UIWindow.OnClearWindows != null)
		{
			UIWindow.OnClearWindows();
		}
	}

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06003340 RID: 13120 RVA: 0x00168E6D File Offset: 0x0016706D
	public static int Count
	{
		get
		{
			return UIWindow.windows.Count;
		}
	}

	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06003341 RID: 13121 RVA: 0x00168E79 File Offset: 0x00167079
	// (set) Token: 0x06003342 RID: 13122 RVA: 0x00168E81 File Offset: 0x00167081
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x06003343 RID: 13123 RVA: 0x00168EA4 File Offset: 0x001670A4
	protected virtual void Resume()
	{
		this.Visible = true;
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x00168EAD File Offset: 0x001670AD
	protected static void ShowLastWindow()
	{
		if (UIWindow.windows.Count > 0)
		{
			UIWindow.windows[UIWindow.windows.Count - 1].Resume();
			return;
		}
		Action onClearWindows = UIWindow.OnClearWindows;
		if (onClearWindows == null)
		{
			return;
		}
		onClearWindows();
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x00168EE8 File Offset: 0x001670E8
	protected static void HideCurrentWindow()
	{
		if (UIWindow.windows.Count > 0)
		{
			UIWindow uiwindow = UIWindow.windows[UIWindow.windows.Count - 1];
			if (uiwindow is UIStackingWindow)
			{
				uiwindow.Visible = false;
				return;
			}
			uiwindow.Close();
		}
	}

	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x06003346 RID: 13126 RVA: 0x00168F2F File Offset: 0x0016712F
	public static UIWindow CurrentWindow
	{
		get
		{
			if (UIWindow.windows.Count > 0)
			{
				return UIWindow.windows[UIWindow.windows.Count - 1];
			}
			return null;
		}
	}

	// Token: 0x04003123 RID: 12579
	protected static List<UIWindow> windows = new List<UIWindow>();

	// Token: 0x04003124 RID: 12580
	public UIRect ScaledWidget;

	// Token: 0x04003126 RID: 12582
	private bool visible = true;
}
