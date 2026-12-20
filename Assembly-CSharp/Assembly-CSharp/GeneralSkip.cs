using System;
using CinemaDirector;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class GeneralSkip : MonoBehaviour
{
	// Token: 0x06000239 RID: 569 RVA: 0x0000F562 File Offset: 0x0000D762
	private void Awake()
	{
		GeneralSkip.Instance = this;
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0000F56C File Offset: 0x0000D76C
	public void Skip()
	{
		try
		{
			if (GeneralSkip.CutsceneObject != null)
			{
				GeneralSkip.CutsceneObject.Stop();
			}
		}
		catch
		{
		}
		if (GeneralSkip.Skipped != null)
		{
			GeneralSkip.Skipped();
		}
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
	public static void Close()
	{
		if (GeneralSkip.Callback != null)
		{
			GeneralSkip.Callback();
		}
		if (GeneralSkip.Instance != null)
		{
			GeneralSkip.Instance.close();
		}
		GeneralSkip.Callback = null;
		GeneralSkip.Instance = null;
		GeneralSkip.CutsceneObject = null;
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000F5F4 File Offset: 0x0000D7F4
	public void close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000F601 File Offset: 0x0000D801
	public static void Show(Cutscene cutsceneobject = null, Action callback = null)
	{
		if (GeneralSkip.Instance == null)
		{
			GeneralSkip.CutsceneObject = cutsceneobject;
			UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("GeneralSkip"), UIManager.Instance.transform);
			if (callback != null)
			{
				GeneralSkip.Callback = callback;
			}
		}
	}

	// Token: 0x040001B2 RID: 434
	public static GeneralSkip Instance;

	// Token: 0x040001B3 RID: 435
	public static Action Callback;

	// Token: 0x040001B4 RID: 436
	public static Cutscene CutsceneObject;

	// Token: 0x040001B5 RID: 437
	public static Action Skipped;
}
