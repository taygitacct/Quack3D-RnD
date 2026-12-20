using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200022A RID: 554
[RequireComponent(typeof(UITexture))]
public class UIColorPickerHSV : MonoBehaviour
{
	// Token: 0x06000DC9 RID: 3529 RVA: 0x00050A28 File Offset: 0x0004EC28
	private void Start()
	{
		if (this.HueStrip != null)
		{
			EventDelegate.Add(this.HueStrip.onChange, new EventDelegate.Callback(this.OnHueChanged));
		}
		this.mTrans = base.transform;
		this.mUITex = base.GetComponent<UITexture>();
		this.mUITex.material = UnityEngine.Object.Instantiate<Material>(this.mUITex.material);
		this.mCam = UICamera.FindCameraForLayer(base.gameObject.layer);
		this.Select(this.value, false);
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x00050AB8 File Offset: 0x0004ECB8
	private void OnDestroy()
	{
		if (this.HueStrip != null)
		{
			EventDelegate.Add(this.HueStrip.onChange, new EventDelegate.Callback(this.OnHueChanged));
		}
		UnityEngine.Object.Destroy(this.mUITex.material);
		UnityEngine.Object.Destroy(this.mUITex);
		UnityEngine.Object.Destroy(this.mTex);
		this.mTex = null;
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x00050B1D File Offset: 0x0004ED1D
	private void OnPress(bool pressed)
	{
		if (base.enabled && pressed && UICamera.currentScheme != UICamera.ControlScheme.Controller)
		{
			this.GetPositionAndSample();
		}
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x00050B37 File Offset: 0x0004ED37
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled)
		{
			this.GetPositionAndSample();
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x00050B48 File Offset: 0x0004ED48
	private void OnPan(Vector2 delta)
	{
		if (base.enabled)
		{
			this.mPos.x = Mathf.Clamp01(this.mPos.x + delta.x);
			this.mPos.y = Mathf.Clamp01(this.mPos.y + delta.y);
			this.Select(this.mPos);
		}
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x00050BB0 File Offset: 0x0004EDB0
	private void GetPositionAndSample()
	{
		Vector3 vector = this.mTrans.InverseTransformPoint(UICamera.lastWorldPosition);
		Vector3[] localCorners = this.mUITex.localCorners;
		if (this.HueStrip != null)
		{
			this.mPos.x = Mathf.Clamp01((vector.x - localCorners[0].x) / (localCorners[2].x - localCorners[0].x));
		}
		this.mPos.y = Mathf.Clamp01((vector.y - localCorners[0].y) / (localCorners[2].y - localCorners[0].y));
		if (this.selectionWidget != null)
		{
			if (this.HueStrip == null)
			{
				vector.x = Mathf.Lerp(localCorners[0].x, localCorners[2].x, 0.5f);
			}
			else
			{
				vector.x = Mathf.Lerp(localCorners[0].x, localCorners[2].x, this.mPos.x);
			}
			vector.y = Mathf.Lerp(localCorners[0].y, localCorners[2].y, this.mPos.y);
			vector = this.mTrans.TransformPoint(vector);
			this.selectionWidget.transform.OverlayPosition(vector, this.mCam.cachedCamera);
		}
		this.SampleCurrentPosition();
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x00050D39 File Offset: 0x0004EF39
	private void SampleCurrentPosition()
	{
		this.value = this.Sample(this.mPos.x, this.mPos.y);
		EventDelegate.Execute(this.onChange);
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x00050D68 File Offset: 0x0004EF68
	public void Select(Vector2 v)
	{
		v.x = Mathf.Clamp01(v.x);
		v.y = Mathf.Clamp01(v.y);
		this.mPos = v;
		if (this.selectionWidget != null)
		{
			Vector3[] localCorners = this.mUITex.localCorners;
			if (this.HueStrip == null)
			{
				v.x = Mathf.Lerp(localCorners[0].x, localCorners[2].x, 0.5f);
			}
			else
			{
				v.x = Mathf.Lerp(localCorners[0].x, localCorners[2].x, this.mPos.x);
			}
			v.y = Mathf.Lerp(localCorners[0].y, localCorners[2].y, this.mPos.y);
			v = this.mTrans.TransformPoint(v);
			this.selectionWidget.transform.OverlayPosition(v, this.mCam.cachedCamera);
		}
		this.value = this.Sample(this.mPos.x, this.mPos.y);
		EventDelegate.Execute(this.onChange);
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x00050EBC File Offset: 0x0004F0BC
	public Vector2 Select(Color c, bool notify = true)
	{
		if (this.mUITex == null)
		{
			this.value = c;
			return this.mPos;
		}
		float num;
		float x;
		float y;
		Color.RGBToHSV(c, out num, out x, out y);
		if (this.HueStrip != null)
		{
			this.mPos.x = x;
			this.mPos.y = y;
			this.HueStrip.Select(c, notify);
		}
		else
		{
			this.mPos.y = num;
		}
		if (this.selectionWidget != null)
		{
			Vector3[] localCorners = this.mUITex.localCorners;
			Vector3 vector;
			if (this.HueStrip == null)
			{
				vector.x = Mathf.Lerp(localCorners[0].x, localCorners[2].x, 0.5f);
			}
			else
			{
				vector.x = Mathf.Lerp(localCorners[0].x, localCorners[2].x, this.mPos.x);
			}
			vector.y = Mathf.Lerp(localCorners[0].y, localCorners[2].y, this.mPos.y);
			vector.z = 0f;
			vector = this.mTrans.TransformPoint(vector);
			this.selectionWidget.transform.OverlayPosition(vector, this.mCam.cachedCamera);
		}
		this.value = c;
		this.SetHueStrip(num);
		if (notify)
		{
			EventDelegate.Execute(this.onChange);
		}
		return this.mPos;
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x00051044 File Offset: 0x0004F244
	public Color Sample(float x, float y)
	{
		if (this.HueStrip != null)
		{
			float num;
			float num2;
			float num3;
			Color.RGBToHSV(this.HueStrip.value, out num, out num2, out num3);
			this.SetHueStrip(num);
			return Color.HSVToRGB(num, x, y);
		}
		return Color.HSVToRGB(y, 1f, 1f);
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x00051095 File Offset: 0x0004F295
	public void OnHueChanged()
	{
		this.SampleCurrentPosition();
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x000510A0 File Offset: 0x0004F2A0
	private void SetHueStrip(float hue)
	{
		if (this.HueStrip != null)
		{
			this.mUITex.material.SetFloat("_Hue", hue);
			if (this.mUITex.drawCall != null)
			{
				this.mUITex.drawCall.dynamicMaterial.SetFloat("_Hue", hue);
			}
		}
	}

	// Token: 0x04000A75 RID: 2677
	public Color value = Color.white;

	// Token: 0x04000A76 RID: 2678
	public UIWidget selectionWidget;

	// Token: 0x04000A77 RID: 2679
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x04000A78 RID: 2680
	public UIColorPickerHSV HueStrip;

	// Token: 0x04000A79 RID: 2681
	[NonSerialized]
	private Transform mTrans;

	// Token: 0x04000A7A RID: 2682
	[NonSerialized]
	private UITexture mUITex;

	// Token: 0x04000A7B RID: 2683
	[NonSerialized]
	private Texture2D mTex;

	// Token: 0x04000A7C RID: 2684
	[NonSerialized]
	private UICamera mCam;

	// Token: 0x04000A7D RID: 2685
	[NonSerialized]
	private Vector2 mPos;
}
