using System;
using UnityEngine;

// Token: 0x020006FB RID: 1787
public class DragRotateSlowDown : MonoBehaviour
{
	// Token: 0x06003405 RID: 13317 RVA: 0x0016CADF File Offset: 0x0016ACDF
	private void Start()
	{
		UICamera.onPress = (UICamera.BoolDelegate)Delegate.Combine(UICamera.onPress, new UICamera.BoolDelegate(this.MyListener));
		if (Input.touchSupported)
		{
			this.rotationSpeed /= 3f;
		}
	}

	// Token: 0x06003406 RID: 13318 RVA: 0x0016CB1A File Offset: 0x0016AD1A
	private void MyListener(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			if (UICamera.isOverUI)
			{
				this.onUI = true;
				return;
			}
		}
		else
		{
			this.onUI = false;
		}
	}

	// Token: 0x06003407 RID: 13319 RVA: 0x0016CB38 File Offset: 0x0016AD38
	private void Update()
	{
		if (Input.GetMouseButton(0) && !this.onUI)
		{
			float num = Input.GetAxis("Mouse X");
			float y = Input.GetAxis("Mouse Y");
			if (Input.touchCount > 0)
			{
				num = Input.touches[0].deltaPosition.x;
				y = Input.touches[0].deltaPosition.y;
			}
			this.theSpeed = new Vector3(-num, y, 0f);
		}
		else
		{
			this.theSpeed = Vector3.Lerp(this.theSpeed, Vector3.zero, Time.deltaTime * this.lerpSpeed);
		}
		base.transform.Rotate(0f, this.theSpeed.x * this.rotationSpeed, 0f);
	}

	// Token: 0x040031D3 RID: 12755
	public float rotationSpeed = 9f;

	// Token: 0x040031D4 RID: 12756
	public float lerpSpeed = 15f;

	// Token: 0x040031D5 RID: 12757
	private Vector3 theSpeed;

	// Token: 0x040031D6 RID: 12758
	private bool onUI;
}
