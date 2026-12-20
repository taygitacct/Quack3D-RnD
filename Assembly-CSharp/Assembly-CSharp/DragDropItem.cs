using System;
using UnityEngine;

// Token: 0x020005C8 RID: 1480
public class DragDropItem : MonoBehaviour
{
	// Token: 0x140000C9 RID: 201
	// (add) Token: 0x06002517 RID: 9495 RVA: 0x000D9BE0 File Offset: 0x000D7DE0
	// (remove) Token: 0x06002518 RID: 9496 RVA: 0x000D9C18 File Offset: 0x000D7E18
	public event DragDropItem.onEvent OnDropEvent;

	// Token: 0x06002519 RID: 9497 RVA: 0x000D9C4D File Offset: 0x000D7E4D
	private void Update()
	{
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x000D9C50 File Offset: 0x000D7E50
	private void Drop()
	{
		this.ResetParentTransform();
		DropSurface component = this.mParent.GetComponent<DropSurface>();
		DropSurface dropSurface = null;
		GameObject current = UICamera.currentTouch.current;
		if (current != null)
		{
			dropSurface = current.GetComponent<DropSurface>();
		}
		string str = "currentTouch.current: ";
		GameObject current2 = UICamera.currentTouch.current;
		Debug.Log(str + ((current2 != null) ? current2.ToString() : null));
		string str2 = "From: ";
		DropSurface dropSurface2 = component;
		Debug.Log(str2 + ((dropSurface2 != null) ? dropSurface2.ToString() : null));
		string str3 = "To: ";
		DropSurface dropSurface3 = dropSurface;
		Debug.Log(str3 + ((dropSurface3 != null) ? dropSurface3.ToString() : null));
		if (this.OnDropEvent != null)
		{
			this.OnDropEvent(this, dropSurface);
		}
		base.GetComponent<Collider>().enabled = true;
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x000D9D0A File Offset: 0x000D7F0A
	private void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x000D9D18 File Offset: 0x000D7F18
	private void OnDrag(Vector2 delta)
	{
		if (UICamera.currentTouchID > -2)
		{
			if (!this.mIsDragging)
			{
				base.GetComponent<Collider>().enabled = false;
				this.mIsDragging = true;
				this.mParent = this.mTrans.parent;
				this.mTrans.parent = DragDropRoot.root;
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.z = 0f;
				this.mTrans.localPosition = localPosition;
				this.mTrans.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
				return;
			}
			this.mTrans.localPosition += delta;
		}
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x000D9DC0 File Offset: 0x000D7FC0
	private void OnPress(bool isPressed)
	{
		Debug.Log("DragDropItem.OnPress(" + isPressed.ToString() + ") -> " + UICamera.lastHit.collider.GetPath());
		if (!isPressed && this.mIsDragging)
		{
			this.mIsDragging = false;
			this.Drop();
		}
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x000D9E0F File Offset: 0x000D800F
	public void ResetParentTransform()
	{
		this.SetParentTransform(this.mParent);
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x000D9E20 File Offset: 0x000D8020
	public void SetParentTransform(Transform tform)
	{
		this.mTrans.parent = tform;
		this.mParent = tform;
		this.mTrans.localPosition = Vector3.zero;
		base.BroadcastMessage("MarkAsChanged", SendMessageOptions.DontRequireReceiver);
		UIGrid component = this.mParent.GetComponent<UIGrid>();
		if (component != null)
		{
			component.repositionNow = true;
		}
		Debug.Log("Parenting >>>> " + base.name);
		base.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x04002322 RID: 8994
	public IUIItem Item;

	// Token: 0x04002323 RID: 8995
	private Transform mTrans;

	// Token: 0x04002324 RID: 8996
	private bool mIsDragging;

	// Token: 0x04002325 RID: 8997
	private Transform mParent;

	// Token: 0x02000BCB RID: 3019
	// (Invoke) Token: 0x06004708 RID: 18184
	public delegate void onEvent(DragDropItem ddItem, DropSurface ds);
}
