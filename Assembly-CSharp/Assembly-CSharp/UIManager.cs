using System;
using Assets.Scripts.UI;
using UnityEngine;

// Token: 0x0200069F RID: 1695
public class UIManager : MonoBehaviour
{
	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x06002F1C RID: 12060 RVA: 0x0012EC20 File Offset: 0x0012CE20
	public static UIManager Instance
	{
		get
		{
			return UIManager.instance;
		}
	}

	// Token: 0x06002F1D RID: 12061 RVA: 0x0012EC27 File Offset: 0x0012CE27
	private void Start()
	{
		UIManager.instance = this;
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Tooltip"), base.transform);
	}

	// Token: 0x06002F1E RID: 12062 RVA: 0x0012EC45 File Offset: 0x0012CE45
	public void AddPTRWatermark(int buildNumber)
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/PTR watermark"), base.transform).GetComponent<PtrWatermark>().Init(buildNumber);
	}

	// Token: 0x06002F1F RID: 12063 RVA: 0x0012EC67 File Offset: 0x0012CE67
	private void OnDestroy()
	{
		UIManager.instance = null;
	}

	// Token: 0x06002F20 RID: 12064 RVA: 0x0012EC6F File Offset: 0x0012CE6F
	public static void Reset()
	{
		ModalWindow.Clear();
		UIWindow.ClearWindows();
		UIContextMenu.Close();
		UIContextIconsMenu.Close();
		UITutorialPopup.Clear();
		UITutorialHighlighter.Close();
	}

	// Token: 0x04002D20 RID: 11552
	public Camera uiCamera;

	// Token: 0x04002D21 RID: 11553
	private static UIManager instance;
}
