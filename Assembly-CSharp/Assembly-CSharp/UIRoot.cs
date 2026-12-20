using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000232 RID: 562
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Root")]
public class UIRoot : MonoBehaviour
{
	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000F10 RID: 3856 RVA: 0x00058909 File Offset: 0x00056B09
	public UIRoot.Constraint constraint
	{
		get
		{
			if (this.fitWidth)
			{
				if (this.fitHeight)
				{
					return UIRoot.Constraint.Fit;
				}
				return UIRoot.Constraint.FitWidth;
			}
			else
			{
				if (this.fitHeight)
				{
					return UIRoot.Constraint.FitHeight;
				}
				return UIRoot.Constraint.Fill;
			}
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0005892C File Offset: 0x00056B2C
	public UIRoot.Scaling activeScaling
	{
		get
		{
			UIRoot.Scaling scaling = this.scalingStyle;
			if (scaling == UIRoot.Scaling.ConstrainedOnMobiles)
			{
				return UIRoot.Scaling.Flexible;
			}
			return scaling;
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00058948 File Offset: 0x00056B48
	public int activeHeight
	{
		get
		{
			if (this.activeScaling == UIRoot.Scaling.Flexible)
			{
				Vector2 screenSize = NGUITools.screenSize;
				float num = screenSize.x / screenSize.y;
				if (screenSize.y < (float)this.minimumHeight)
				{
					screenSize.y = (float)this.minimumHeight;
					screenSize.x = screenSize.y * num;
				}
				else if (screenSize.y > (float)this.maximumHeight)
				{
					screenSize.y = (float)this.maximumHeight;
					screenSize.x = screenSize.y * num;
				}
				int num2 = Mathf.RoundToInt((this.shrinkPortraitUI && screenSize.y > screenSize.x) ? (screenSize.y / num) : screenSize.y);
				num2 = (this.adjustByDPI ? NGUIMath.AdjustByDPI((float)num2) : num2);
				return Mathf.Clamp(num2, this.minimumHeight, this.maximumHeight);
			}
			UIRoot.Constraint constraint = this.constraint;
			if (constraint == UIRoot.Constraint.FitHeight)
			{
				return this.manualHeight;
			}
			Vector2 screenSize2 = NGUITools.screenSize;
			float num3 = screenSize2.x / screenSize2.y;
			float num4 = (float)this.manualWidth / (float)this.manualHeight;
			switch (constraint)
			{
			case UIRoot.Constraint.Fit:
				if (num4 <= num3)
				{
					return this.manualHeight;
				}
				return Mathf.RoundToInt((float)this.manualWidth / num3);
			case UIRoot.Constraint.Fill:
				if (num4 >= num3)
				{
					return this.manualHeight;
				}
				return Mathf.RoundToInt((float)this.manualWidth / num3);
			case UIRoot.Constraint.FitWidth:
				return Mathf.RoundToInt((float)this.manualWidth / num3);
			default:
				return this.manualHeight;
			}
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00058AC4 File Offset: 0x00056CC4
	public float pixelSizeAdjustment
	{
		get
		{
			int num = Mathf.RoundToInt(NGUITools.screenSize.y);
			if (num != -1)
			{
				return this.GetPixelSizeAdjustment(num);
			}
			return 1f;
		}
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00058AF4 File Offset: 0x00056CF4
	public static float GetPixelSizeAdjustment(GameObject go)
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(go);
		if (!(uiroot != null))
		{
			return 1f;
		}
		return uiroot.pixelSizeAdjustment;
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x00058B20 File Offset: 0x00056D20
	public float GetPixelSizeAdjustment(int height)
	{
		height = Mathf.Max(2, height);
		if (this.activeScaling == UIRoot.Scaling.Constrained)
		{
			return (float)this.activeHeight / (float)height;
		}
		if (height < this.minimumHeight)
		{
			return (float)this.minimumHeight / (float)height;
		}
		if (height > this.maximumHeight)
		{
			return (float)this.maximumHeight / (float)height;
		}
		return 1f;
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x00058B77 File Offset: 0x00056D77
	protected virtual void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x00058B85 File Offset: 0x00056D85
	protected virtual void OnEnable()
	{
		UIRoot.list.Add(this);
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x00058B92 File Offset: 0x00056D92
	protected virtual void OnDisable()
	{
		UIRoot.list.Remove(this);
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x00058BA0 File Offset: 0x00056DA0
	protected virtual void Start()
	{
		UIOrthoCamera componentInChildren = base.GetComponentInChildren<UIOrthoCamera>();
		if (componentInChildren != null)
		{
			Debug.LogWarning("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", componentInChildren);
			Camera component = componentInChildren.gameObject.GetComponent<Camera>();
			componentInChildren.enabled = false;
			if (component != null)
			{
				component.orthographicSize = 1f;
				return;
			}
		}
		else
		{
			this.UpdateScale(false);
		}
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x00058BF7 File Offset: 0x00056DF7
	private void Update()
	{
		this.UpdateScale(true);
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x00058C00 File Offset: 0x00056E00
	public void UpdateScale(bool updateAnchors = true)
	{
		if (this.mTrans != null)
		{
			float num = (float)this.activeHeight;
			if (num > 0f)
			{
				float num2 = 2f / num;
				Vector3 localScale = this.mTrans.localScale;
				if (Mathf.Abs(localScale.x - num2) > 1E-45f || Mathf.Abs(localScale.y - num2) > 1E-45f || Mathf.Abs(localScale.z - num2) > 1E-45f)
				{
					this.mTrans.localScale = new Vector3(num2, num2, num2);
					if (updateAnchors)
					{
						base.BroadcastMessage("UpdateAnchors", SendMessageOptions.DontRequireReceiver);
					}
				}
			}
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x00058CA0 File Offset: 0x00056EA0
	public static void Broadcast(string funcName)
	{
		int i = 0;
		int count = UIRoot.list.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.list[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00058CE4 File Offset: 0x00056EE4
	public static void Broadcast(string funcName, object param)
	{
		if (param == null)
		{
			Debug.LogError("SendMessage is bugged when you try to pass 'null' in the parameter field. It behaves as if no parameter was specified.");
			return;
		}
		int i = 0;
		int count = UIRoot.list.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.list[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x04000B1A RID: 2842
	public static List<UIRoot> list = new List<UIRoot>();

	// Token: 0x04000B1B RID: 2843
	public UIRoot.Scaling scalingStyle;

	// Token: 0x04000B1C RID: 2844
	public int manualWidth = 1280;

	// Token: 0x04000B1D RID: 2845
	public int manualHeight = 720;

	// Token: 0x04000B1E RID: 2846
	public int minimumHeight = 320;

	// Token: 0x04000B1F RID: 2847
	public int maximumHeight = 1536;

	// Token: 0x04000B20 RID: 2848
	public bool fitWidth;

	// Token: 0x04000B21 RID: 2849
	public bool fitHeight = true;

	// Token: 0x04000B22 RID: 2850
	public bool adjustByDPI;

	// Token: 0x04000B23 RID: 2851
	public bool shrinkPortraitUI;

	// Token: 0x04000B24 RID: 2852
	private Transform mTrans;

	// Token: 0x020009AB RID: 2475
	[DoNotObfuscateNGUI]
	public enum Scaling
	{
		// Token: 0x04003DF8 RID: 15864
		Flexible,
		// Token: 0x04003DF9 RID: 15865
		Constrained,
		// Token: 0x04003DFA RID: 15866
		ConstrainedOnMobiles
	}

	// Token: 0x020009AC RID: 2476
	[DoNotObfuscateNGUI]
	public enum Constraint
	{
		// Token: 0x04003DFC RID: 15868
		Fit,
		// Token: 0x04003DFD RID: 15869
		Fill,
		// Token: 0x04003DFE RID: 15870
		FitWidth,
		// Token: 0x04003DFF RID: 15871
		FitHeight
	}
}
