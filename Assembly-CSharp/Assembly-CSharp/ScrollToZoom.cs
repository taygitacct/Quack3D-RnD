using System;
using UnityEngine;

// Token: 0x020003C5 RID: 965
public class ScrollToZoom : MonoBehaviour
{
	// Token: 0x06001F66 RID: 8038 RVA: 0x000C0EBD File Offset: 0x000BF0BD
	private void Start()
	{
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x000C0EC0 File Offset: 0x000BF0C0
	private void LateUpdate()
	{
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			this.maxZoom += this.speed;
		}
		if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			this.maxZoom -= this.speed;
		}
		this.zoom += (this.maxZoom - this.zoom) * Time.deltaTime * 2f;
		this.zoomObject.transform.localScale = Vector3.one * this.zoom;
	}

	// Token: 0x040018A6 RID: 6310
	public GameObject zoomObject;

	// Token: 0x040018A7 RID: 6311
	public float maxZoom = 1f;

	// Token: 0x040018A8 RID: 6312
	public float minZoom = 1f;

	// Token: 0x040018A9 RID: 6313
	public float zoom = 1f;

	// Token: 0x040018AA RID: 6314
	public float speed = 0.3f;
}
