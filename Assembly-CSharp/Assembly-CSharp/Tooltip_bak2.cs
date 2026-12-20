using System;
using UnityEngine;

// Token: 0x0200063F RID: 1599
public class Tooltip_bak2 : MonoBehaviour
{
	// Token: 0x17000492 RID: 1170
	// (get) Token: 0x06002912 RID: 10514 RVA: 0x000F0707 File Offset: 0x000EE907
	public static bool isVisible
	{
		get
		{
			return Tooltip_bak2.mInstance != null && Tooltip_bak2.mInstance.mTarget == 1f;
		}
	}

	// Token: 0x06002913 RID: 10515 RVA: 0x000F0729 File Offset: 0x000EE929
	private void Awake()
	{
		Tooltip_bak2.mInstance = this;
	}

	// Token: 0x06002914 RID: 10516 RVA: 0x000F0731 File Offset: 0x000EE931
	private void OnDestroy()
	{
		Tooltip_bak2.mInstance = null;
	}

	// Token: 0x06002915 RID: 10517 RVA: 0x000F073C File Offset: 0x000EE93C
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

	// Token: 0x06002916 RID: 10518 RVA: 0x000F07A4 File Offset: 0x000EE9A4
	protected virtual void Update()
	{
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

	// Token: 0x06002917 RID: 10519 RVA: 0x000F0898 File Offset: 0x000EEA98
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

	// Token: 0x06002918 RID: 10520 RVA: 0x000F08D8 File Offset: 0x000EEAD8
	protected virtual void SetText(string tooltipText, Vector3 position, UIWidget.Pivot alignment)
	{
		if (!(this.text != null) || string.IsNullOrEmpty(tooltipText))
		{
			this.mTarget = 0f;
			return;
		}
		this.mTarget = 1f;
		this.text.text = tooltipText;
		this.mPos = position;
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
			this.mTrans.localPosition = this.mPos;
			return;
		}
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

	// Token: 0x06002919 RID: 10521 RVA: 0x000F0CEA File Offset: 0x000EEEEA
	public static void ShowText(string tooltipText, UIWidget.Pivot alignment = UIWidget.Pivot.TopLeft)
	{
		if (Tooltip_bak2.mInstance != null)
		{
			Tooltip_bak2.mInstance.SetText(tooltipText, Input.mousePosition, alignment);
		}
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x000F0D0A File Offset: 0x000EEF0A
	public static void ShowTextAt(string tooltipText, Vector3 position, UIWidget.Pivot alignment = UIWidget.Pivot.Center)
	{
		if (Tooltip_bak2.mInstance != null)
		{
			Tooltip_bak2.mInstance.SetText(tooltipText, position, alignment);
		}
	}

	// Token: 0x0600291B RID: 10523 RVA: 0x000F0D26 File Offset: 0x000EEF26
	public static void Hide()
	{
		if (Tooltip_bak2.mInstance != null)
		{
			Tooltip_bak2.mInstance.mTarget = 0f;
		}
	}

	// Token: 0x040026E6 RID: 9958
	protected static Tooltip_bak2 mInstance;

	// Token: 0x040026E7 RID: 9959
	public Camera uiCamera;

	// Token: 0x040026E8 RID: 9960
	public UILabel text;

	// Token: 0x040026E9 RID: 9961
	public UISprite background;

	// Token: 0x040026EA RID: 9962
	public float appearSpeed = 10f;

	// Token: 0x040026EB RID: 9963
	public bool scalingTransitions = true;

	// Token: 0x040026EC RID: 9964
	protected Transform mTrans;

	// Token: 0x040026ED RID: 9965
	protected float mTarget;

	// Token: 0x040026EE RID: 9966
	protected float mCurrent;

	// Token: 0x040026EF RID: 9967
	protected Vector3 mPos;

	// Token: 0x040026F0 RID: 9968
	protected Vector3 mSize = Vector3.zero;

	// Token: 0x040026F1 RID: 9969
	protected UIWidget[] mWidgets;
}
