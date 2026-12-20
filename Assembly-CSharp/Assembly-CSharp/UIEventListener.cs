using System;
using UnityEngine;

// Token: 0x02000209 RID: 521
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	// Token: 0x170000EB RID: 235
	// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00043F60 File Offset: 0x00042160
	private bool isColliderEnabled
	{
		get
		{
			if (!this.needsActiveCollider)
			{
				return true;
			}
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x00043FA6 File Offset: 0x000421A6
	private void OnSubmit()
	{
		if (this.isColliderEnabled && this.onSubmit != null)
		{
			this.onSubmit(base.gameObject);
		}
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x00043FC9 File Offset: 0x000421C9
	private void OnClick()
	{
		if (this.isColliderEnabled && this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x00043FEC File Offset: 0x000421EC
	private void OnDoubleClick()
	{
		if (this.isColliderEnabled && this.onDoubleClick != null)
		{
			this.onDoubleClick(base.gameObject);
		}
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x0004400F File Offset: 0x0004220F
	private void OnHover(bool isOver)
	{
		if (this.isColliderEnabled && this.onHover != null)
		{
			this.onHover(base.gameObject, isOver);
		}
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x00044033 File Offset: 0x00042233
	private void OnPress(bool isPressed)
	{
		if (this.isColliderEnabled && this.onPress != null)
		{
			this.onPress(base.gameObject, isPressed);
		}
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x00044057 File Offset: 0x00042257
	private void OnSelect(bool selected)
	{
		if (this.isColliderEnabled && this.onSelect != null)
		{
			this.onSelect(base.gameObject, selected);
		}
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x0004407B File Offset: 0x0004227B
	private void OnScroll(float delta)
	{
		if (this.isColliderEnabled && this.onScroll != null)
		{
			this.onScroll(base.gameObject, delta);
		}
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0004409F File Offset: 0x0004229F
	private void OnDragStart()
	{
		if (this.onDragStart != null)
		{
			this.onDragStart(base.gameObject);
		}
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x000440BA File Offset: 0x000422BA
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag != null)
		{
			this.onDrag(base.gameObject, delta);
		}
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x000440D6 File Offset: 0x000422D6
	private void OnDragOver()
	{
		if (this.isColliderEnabled && this.onDragOver != null)
		{
			this.onDragOver(base.gameObject);
		}
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x000440F9 File Offset: 0x000422F9
	private void OnDragOut()
	{
		if (this.isColliderEnabled && this.onDragOut != null)
		{
			this.onDragOut(base.gameObject);
		}
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x0004411C File Offset: 0x0004231C
	private void OnDragEnd()
	{
		if (this.onDragEnd != null)
		{
			this.onDragEnd(base.gameObject);
		}
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x00044137 File Offset: 0x00042337
	private void OnDrop(GameObject go)
	{
		if (this.isColliderEnabled && this.onDrop != null)
		{
			this.onDrop(base.gameObject, go);
		}
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x0004415B File Offset: 0x0004235B
	private void OnKey(KeyCode key)
	{
		if (this.isColliderEnabled && this.onKey != null)
		{
			this.onKey(base.gameObject, key);
		}
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x0004417F File Offset: 0x0004237F
	private void OnTooltip(bool show)
	{
		if (this.isColliderEnabled && this.onTooltip != null)
		{
			this.onTooltip(base.gameObject, show);
		}
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x000441A4 File Offset: 0x000423A4
	public void Clear()
	{
		this.onSubmit = null;
		this.onClick = null;
		this.onDoubleClick = null;
		this.onHover = null;
		this.onPress = null;
		this.onSelect = null;
		this.onScroll = null;
		this.onDragStart = null;
		this.onDrag = null;
		this.onDragOver = null;
		this.onDragOut = null;
		this.onDragEnd = null;
		this.onDrop = null;
		this.onKey = null;
		this.onTooltip = null;
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x0004421C File Offset: 0x0004241C
	public static UIEventListener Get(GameObject go)
	{
		UIEventListener uieventListener = go.GetComponent<UIEventListener>();
		if (uieventListener == null)
		{
			uieventListener = go.AddComponent<UIEventListener>();
		}
		return uieventListener;
	}

	// Token: 0x0400090B RID: 2315
	public object parameter;

	// Token: 0x0400090C RID: 2316
	public UIEventListener.VoidDelegate onSubmit;

	// Token: 0x0400090D RID: 2317
	public UIEventListener.VoidDelegate onClick;

	// Token: 0x0400090E RID: 2318
	public UIEventListener.VoidDelegate onDoubleClick;

	// Token: 0x0400090F RID: 2319
	public UIEventListener.BoolDelegate onHover;

	// Token: 0x04000910 RID: 2320
	public UIEventListener.BoolDelegate onPress;

	// Token: 0x04000911 RID: 2321
	public UIEventListener.BoolDelegate onSelect;

	// Token: 0x04000912 RID: 2322
	public UIEventListener.FloatDelegate onScroll;

	// Token: 0x04000913 RID: 2323
	public UIEventListener.VoidDelegate onDragStart;

	// Token: 0x04000914 RID: 2324
	public UIEventListener.VectorDelegate onDrag;

	// Token: 0x04000915 RID: 2325
	public UIEventListener.VoidDelegate onDragOver;

	// Token: 0x04000916 RID: 2326
	public UIEventListener.VoidDelegate onDragOut;

	// Token: 0x04000917 RID: 2327
	public UIEventListener.VoidDelegate onDragEnd;

	// Token: 0x04000918 RID: 2328
	public UIEventListener.ObjectDelegate onDrop;

	// Token: 0x04000919 RID: 2329
	public UIEventListener.KeyCodeDelegate onKey;

	// Token: 0x0400091A RID: 2330
	public UIEventListener.BoolDelegate onTooltip;

	// Token: 0x0400091B RID: 2331
	public bool needsActiveCollider = true;

	// Token: 0x02000969 RID: 2409
	// (Invoke) Token: 0x06003F17 RID: 16151
	public delegate void VoidDelegate(GameObject go);

	// Token: 0x0200096A RID: 2410
	// (Invoke) Token: 0x06003F1B RID: 16155
	public delegate void BoolDelegate(GameObject go, bool state);

	// Token: 0x0200096B RID: 2411
	// (Invoke) Token: 0x06003F1F RID: 16159
	public delegate void FloatDelegate(GameObject go, float delta);

	// Token: 0x0200096C RID: 2412
	// (Invoke) Token: 0x06003F23 RID: 16163
	public delegate void VectorDelegate(GameObject go, Vector2 delta);

	// Token: 0x0200096D RID: 2413
	// (Invoke) Token: 0x06003F27 RID: 16167
	public delegate void ObjectDelegate(GameObject go, GameObject obj);

	// Token: 0x0200096E RID: 2414
	// (Invoke) Token: 0x06003F2B RID: 16171
	public delegate void KeyCodeDelegate(GameObject go, KeyCode key);
}
