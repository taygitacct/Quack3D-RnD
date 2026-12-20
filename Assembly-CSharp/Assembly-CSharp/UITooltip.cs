using System;
using UnityEngine;

// Token: 0x0200023A RID: 570
[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0005C135 File Offset: 0x0005A335
	public static bool isVisible
	{
		get
		{
			return UITooltip.mInstance != null && UITooltip.mInstance.mTarget == 1f;
		}
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x0005C157 File Offset: 0x0005A357
	private void Awake()
	{
		UITooltip.mInstance = this;
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x0005C15F File Offset: 0x0005A35F
	private void OnDestroy()
	{
		UITooltip.mInstance = null;
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x0005C168 File Offset: 0x0005A368
	protected virtual void Start()
	{
		this.mTrans = base.transform;
		this.mWidgets = base.GetComponentsInChildren<UIWidget>();
		this.mPos = this.mTrans.localPosition;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.SetAlpha(0f);
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x0005C1D0 File Offset: 0x0005A3D0
	protected virtual void Update()
	{
		if (this.mTooltip != UICamera.tooltipObject)
		{
			this.mTooltip = null;
			this.mTarget = 0f;
		}
		if (this.mCurrent != this.mTarget)
		{
			this.mCurrent = Mathf.Lerp(this.mCurrent, this.mTarget, RealTime.deltaTime * this.appearSpeed);
			if (Mathf.Abs(this.mCurrent - this.mTarget) < 0.001f)
			{
				this.mCurrent = this.mTarget;
			}
			this.SetAlpha(this.mCurrent * this.mCurrent);
			if (this.scalingTransitions)
			{
				Vector3 vector = this.mSize * 0.25f;
				vector.y = -vector.y;
				Vector3 localScale = Vector3.one * (1.5f - this.mCurrent * 0.5f);
				Vector3 localPosition = Vector3.Lerp(this.mPos - vector, this.mPos, this.mCurrent);
				this.mTrans.localPosition = localPosition;
				this.mTrans.localScale = localScale;
			}
		}
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x0005C2E8 File Offset: 0x0005A4E8
	protected virtual void SetAlpha(float val)
	{
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			UIWidget uiwidget = this.mWidgets[i];
			Color color = uiwidget.color;
			color.a = val;
			uiwidget.color = color;
			i++;
		}
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x0005C328 File Offset: 0x0005A528
	protected virtual void SetText(string tooltipText)
	{
		if (!(this.text != null) || string.IsNullOrEmpty(tooltipText))
		{
			this.mTooltip = null;
			this.mTarget = 0f;
			return;
		}
		this.mTarget = 1f;
		this.mTooltip = UICamera.tooltipObject;
		this.text.text = tooltipText;
		this.mPos = UICamera.lastEventPosition;
		Transform transform = this.text.transform;
		Vector3 localPosition = transform.localPosition;
		Vector3 localScale = transform.localScale;
		this.mSize = this.text.printedSize;
		this.mSize.x = this.mSize.x * localScale.x;
		this.mSize.y = this.mSize.y * localScale.y;
		if (this.background != null)
		{
			Vector4 border = this.background.border;
			this.mSize.x = this.mSize.x + (border.x + border.z + (localPosition.x - border.x) * 2f);
			this.mSize.y = this.mSize.y + (border.y + border.w + (-localPosition.y - border.y) * 2f);
			this.background.width = Mathf.RoundToInt(this.mSize.x);
			this.background.height = Mathf.RoundToInt(this.mSize.y);
		}
		if (this.uiCamera != null)
		{
			this.mPos.x = Mathf.Clamp01(this.mPos.x / (float)Screen.width);
			this.mPos.y = Mathf.Clamp01(this.mPos.y / (float)Screen.height);
			float num = this.uiCamera.orthographicSize / this.mTrans.parent.lossyScale.y;
			float num2 = (float)Screen.height * 0.5f / num;
			Vector2 vector = new Vector2(num2 * this.mSize.x / (float)Screen.width, num2 * this.mSize.y / (float)Screen.height);
			this.mPos.x = Mathf.Min(this.mPos.x, 1f - vector.x);
			this.mPos.y = Mathf.Max(this.mPos.y, vector.y);
			this.mTrans.position = this.uiCamera.ViewportToWorldPoint(this.mPos);
			this.mPos = this.mTrans.localPosition;
			this.mPos.x = Mathf.Round(this.mPos.x);
			this.mPos.y = Mathf.Round(this.mPos.y);
		}
		else
		{
			if (this.mPos.x + this.mSize.x > (float)Screen.width)
			{
				this.mPos.x = (float)Screen.width - this.mSize.x;
			}
			if (this.mPos.y - this.mSize.y < 0f)
			{
				this.mPos.y = this.mSize.y;
			}
			this.mPos.x = this.mPos.x - (float)Screen.width * 0.5f;
			this.mPos.y = this.mPos.y - (float)Screen.height * 0.5f;
		}
		this.mTrans.localPosition = this.mPos;
		if (this.tooltipRoot != null)
		{
			this.tooltipRoot.BroadcastMessage("UpdateAnchors");
			return;
		}
		this.text.BroadcastMessage("UpdateAnchors");
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x0005C6F2 File Offset: 0x0005A8F2
	[Obsolete("Use UITooltip.Show instead")]
	public static void ShowText(string text)
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.SetText(text);
		}
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x0005C70C File Offset: 0x0005A90C
	public static void Show(string text)
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.SetText(text);
		}
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x0005C726 File Offset: 0x0005A926
	public static void Hide()
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.mTooltip = null;
			UITooltip.mInstance.mTarget = 0f;
		}
	}

	// Token: 0x04000B6D RID: 2925
	protected static UITooltip mInstance;

	// Token: 0x04000B6E RID: 2926
	public Camera uiCamera;

	// Token: 0x04000B6F RID: 2927
	public UILabel text;

	// Token: 0x04000B70 RID: 2928
	public GameObject tooltipRoot;

	// Token: 0x04000B71 RID: 2929
	public UISprite background;

	// Token: 0x04000B72 RID: 2930
	public float appearSpeed = 10f;

	// Token: 0x04000B73 RID: 2931
	public bool scalingTransitions = true;

	// Token: 0x04000B74 RID: 2932
	protected GameObject mTooltip;

	// Token: 0x04000B75 RID: 2933
	protected Transform mTrans;

	// Token: 0x04000B76 RID: 2934
	protected float mTarget;

	// Token: 0x04000B77 RID: 2935
	protected float mCurrent;

	// Token: 0x04000B78 RID: 2936
	protected Vector3 mPos;

	// Token: 0x04000B79 RID: 2937
	protected Vector3 mSize = Vector3.zero;

	// Token: 0x04000B7A RID: 2938
	protected UIWidget[] mWidgets;
}
