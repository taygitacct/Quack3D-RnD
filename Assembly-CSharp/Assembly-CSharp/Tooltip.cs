using System;
using UnityEngine;

// Token: 0x0200063D RID: 1597
public class Tooltip : MonoBehaviour
{
	// Token: 0x17000490 RID: 1168
	// (get) Token: 0x060028FA RID: 10490 RVA: 0x000EFDE9 File Offset: 0x000EDFE9
	public static bool isVisible
	{
		get
		{
			return Tooltip.mInstance != null && Tooltip.mInstance.mTarget == 1f;
		}
	}

	// Token: 0x060028FB RID: 10491 RVA: 0x000EFE0B File Offset: 0x000EE00B
	private void Awake()
	{
		Tooltip.mInstance = this;
	}

	// Token: 0x060028FC RID: 10492 RVA: 0x000EFE13 File Offset: 0x000EE013
	private void OnDestroy()
	{
		Tooltip.mInstance = null;
	}

	// Token: 0x060028FD RID: 10493 RVA: 0x000EFE1C File Offset: 0x000EE01C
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

	// Token: 0x060028FE RID: 10494 RVA: 0x000EFE84 File Offset: 0x000EE084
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

	// Token: 0x060028FF RID: 10495 RVA: 0x000EFF9C File Offset: 0x000EE19C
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

	// Token: 0x06002900 RID: 10496 RVA: 0x000EFFDC File Offset: 0x000EE1DC
	protected virtual void SetText(string tooltipText, Vector3 tooltipPosition, UIWidget.Pivot alignment, Color? color = null)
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
		if (color != null)
		{
			this.text.color = color.Value;
		}
		this.mPos = tooltipPosition;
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
			float f = this.mSize.y;
			if (this.mSize.y < 100f)
			{
				f = 100f;
			}
			this.background.height = Mathf.RoundToInt(f);
			this.mSize.x = (float)this.background.width;
			this.mSize.y = (float)this.background.height;
		}
		if (this.uiCamera != null)
		{
			this.mPos.x = Mathf.Clamp01(this.mPos.x / (float)Screen.width);
			this.mPos.y = Mathf.Clamp01(this.mPos.y / (float)Screen.height);
			float num = this.uiCamera.orthographicSize / this.mTrans.parent.lossyScale.y;
			float num2 = (float)Screen.height * 0.5f / num;
			Vector2 vector = new Vector2(num2 * this.mSize.x / (float)Screen.width, num2 * this.mSize.y / (float)Screen.height);
			if (alignment != UIWidget.Pivot.BottomLeft && alignment != UIWidget.Pivot.Left && alignment != UIWidget.Pivot.TopLeft)
			{
				if (alignment == UIWidget.Pivot.BottomRight || alignment == UIWidget.Pivot.Right || alignment == UIWidget.Pivot.TopRight)
				{
					this.mPos.x = this.mPos.x - vector.x;
				}
				else
				{
					this.mPos.x = this.mPos.x - vector.x / 2f;
				}
			}
			if (alignment != UIWidget.Pivot.TopLeft && alignment != UIWidget.Pivot.Top && alignment != UIWidget.Pivot.TopRight)
			{
				if (alignment == UIWidget.Pivot.BottomLeft || alignment == UIWidget.Pivot.Bottom || alignment == UIWidget.Pivot.BottomRight)
				{
					this.mPos.y = this.mPos.y + vector.y;
				}
				else
				{
					this.mPos.y = this.mPos.y + vector.y / 2f;
				}
			}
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

	// Token: 0x06002901 RID: 10497 RVA: 0x000F0498 File Offset: 0x000EE698
	public static void Hide()
	{
		if (Tooltip.mInstance != null)
		{
			Tooltip.mInstance.mTooltip = null;
			Tooltip.mInstance.mTarget = 0f;
		}
	}

	// Token: 0x06002902 RID: 10498 RVA: 0x000F04C1 File Offset: 0x000EE6C1
	public static void ShowAtMousePosition(string tooltipText, UIWidget.Pivot alignment = UIWidget.Pivot.TopLeft, Color? color = null)
	{
		if (Tooltip.mInstance != null)
		{
			Tooltip.mInstance.SetText(tooltipText, Input.mousePosition, alignment, color);
		}
	}

	// Token: 0x06002903 RID: 10499 RVA: 0x000F04E4 File Offset: 0x000EE6E4
	public static void ShowAtPosition(string tooltipText, Vector3 position, UIWidget.Pivot alignment = UIWidget.Pivot.BottomRight)
	{
		if (Tooltip.mInstance != null)
		{
			Tooltip.mInstance.SetText(tooltipText, position, alignment, null);
		}
	}

	// Token: 0x040026D2 RID: 9938
	protected static Tooltip mInstance;

	// Token: 0x040026D3 RID: 9939
	public Camera uiCamera;

	// Token: 0x040026D4 RID: 9940
	public UILabel text;

	// Token: 0x040026D5 RID: 9941
	public GameObject tooltipRoot;

	// Token: 0x040026D6 RID: 9942
	public UISprite background;

	// Token: 0x040026D7 RID: 9943
	public float appearSpeed = 10f;

	// Token: 0x040026D8 RID: 9944
	public bool scalingTransitions = true;

	// Token: 0x040026D9 RID: 9945
	protected GameObject mTooltip;

	// Token: 0x040026DA RID: 9946
	protected Transform mTrans;

	// Token: 0x040026DB RID: 9947
	protected float mTarget;

	// Token: 0x040026DC RID: 9948
	protected float mCurrent;

	// Token: 0x040026DD RID: 9949
	protected Vector3 mPos;

	// Token: 0x040026DE RID: 9950
	protected Vector3 mSize = Vector3.zero;

	// Token: 0x040026DF RID: 9951
	protected UIWidget[] mWidgets;
}
