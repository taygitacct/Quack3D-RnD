using System;
using UnityEngine;

// Token: 0x02000711 RID: 1809
public class RenderToTexture : MonoBehaviour
{
	// Token: 0x06003464 RID: 13412 RVA: 0x001705B8 File Offset: 0x0016E7B8
	private void Start()
	{
		if (!this.cam)
		{
			this.cam = base.GetComponent<Camera>();
			if (!this.cam)
			{
				Debug.Log("No Camera was found on " + base.gameObject.name + " to use RenderToTexture.");
				Debug.Log("Please remove the RenderToTexture script or attach a Camera with a target Render Texture");
			}
		}
	}

	// Token: 0x06003465 RID: 13413 RVA: 0x00170614 File Offset: 0x0016E814
	private void OnDestroy()
	{
		if (!this.cam.targetTexture)
		{
			return;
		}
		this.cam.targetTexture.Release();
	}

	// Token: 0x04003236 RID: 12854
	public Camera cam;

	// Token: 0x04003237 RID: 12855
	private bool released;
}
