using System;
using UnityEngine;

// Token: 0x0200023B RID: 571
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
public class UIViewport : MonoBehaviour
{
	// Token: 0x06000FB1 RID: 4017 RVA: 0x0005C774 File Offset: 0x0005A974
	private void Start()
	{
		this.mCam = base.GetComponent<Camera>();
		if (this.sourceCamera == null)
		{
			this.sourceCamera = Camera.main;
		}
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0005C79C File Offset: 0x0005A99C
	private void LateUpdate()
	{
		if (this.topLeft != null && this.bottomRight != null)
		{
			if (this.topLeft.gameObject.activeInHierarchy)
			{
				Vector3 vector = this.sourceCamera.WorldToScreenPoint(this.topLeft.position);
				Vector3 vector2 = this.sourceCamera.WorldToScreenPoint(this.bottomRight.position);
				Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
				float num = this.fullSize * rect.height;
				if (rect != this.mCam.rect)
				{
					this.mCam.rect = rect;
				}
				if (this.mCam.orthographicSize != num)
				{
					this.mCam.orthographicSize = num;
				}
				this.mCam.enabled = true;
				return;
			}
			this.mCam.enabled = false;
		}
	}

	// Token: 0x04000B7B RID: 2939
	public Camera sourceCamera;

	// Token: 0x04000B7C RID: 2940
	public Transform topLeft;

	// Token: 0x04000B7D RID: 2941
	public Transform bottomRight;

	// Token: 0x04000B7E RID: 2942
	public float fullSize = 1f;

	// Token: 0x04000B7F RID: 2943
	private Camera mCam;
}
