using System;
using UnityEngine;

// Token: 0x020005FB RID: 1531
public class NamePlates : MonoBehaviour
{
	// Token: 0x060026BE RID: 9918 RVA: 0x000E4E00 File Offset: 0x000E3000
	private void Awake()
	{
		NamePlates.mInstance = this;
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x000E4E08 File Offset: 0x000E3008
	public void OnDestroy()
	{
		NamePlates.mInstance = null;
	}

	// Token: 0x060026C0 RID: 9920 RVA: 0x000E4E10 File Offset: 0x000E3010
	public static void PushHidden()
	{
		UIPanel uipanel = (NamePlates.mInstance != null) ? NamePlates.mInstance.GetComponent<UIPanel>() : null;
		if (NamePlates.hideRequests++ == 0 && uipanel != null)
		{
			NamePlates.alphaBeforeHide = uipanel.alpha;
			uipanel.alpha = 0f;
		}
	}

	// Token: 0x060026C1 RID: 9921 RVA: 0x000E4E68 File Offset: 0x000E3068
	public static void PopHidden()
	{
		if (NamePlates.hideRequests == 0)
		{
			return;
		}
		UIPanel uipanel = (NamePlates.mInstance != null) ? NamePlates.mInstance.GetComponent<UIPanel>() : null;
		if (--NamePlates.hideRequests == 0 && uipanel != null)
		{
			uipanel.alpha = NamePlates.alphaBeforeHide;
		}
	}

	// Token: 0x060026C2 RID: 9922 RVA: 0x000E4EBB File Offset: 0x000E30BB
	public static NamePlate Create(Entity entity)
	{
		if (NamePlates.mInstance == null)
		{
			return null;
		}
		return NamePlates.mInstance.CreateNamePlate(entity);
	}

	// Token: 0x060026C3 RID: 9923 RVA: 0x000E4ED7 File Offset: 0x000E30D7
	public static void Destroy(NamePlate namePlate)
	{
		namePlate.RemoveNamePlate();
		NamePlates.mInstance.NamePlatePool.Release(namePlate.gameObject);
	}

	// Token: 0x060026C4 RID: 9924 RVA: 0x000E4EF4 File Offset: 0x000E30F4
	private NamePlate CreateNamePlate(Entity entity)
	{
		NamePlate namePlate = this.GetNamePlate(entity);
		namePlate.gameObject.transform.SetParent(base.transform, false);
		return namePlate;
	}

	// Token: 0x060026C5 RID: 9925 RVA: 0x000E4F14 File Offset: 0x000E3114
	private NamePlate GetNamePlate(Entity entity)
	{
		if (NamePlates.namePlateObject == null || this.NamePlatePool == null)
		{
			NamePlates.namePlateObject = Resources.Load<GameObject>("NamePlate_MainCam");
			this.NamePlatePool = new ObjectPool<GameObject>(NamePlates.namePlateObject, 0);
		}
		NamePlate component = this.NamePlatePool.Get().GetComponent<NamePlate>();
		component.Init(entity, this.mainCamera);
		return component;
	}

	// Token: 0x040024A3 RID: 9379
	public static GameObject namePlateObject;

	// Token: 0x040024A4 RID: 9380
	public Camera mainCamera;

	// Token: 0x040024A5 RID: 9381
	private ObjectPool<GameObject> NamePlatePool;

	// Token: 0x040024A6 RID: 9382
	private static NamePlates mInstance;

	// Token: 0x040024A7 RID: 9383
	private static int hideRequests;

	// Token: 0x040024A8 RID: 9384
	private static float alphaBeforeHide = 1f;
}
