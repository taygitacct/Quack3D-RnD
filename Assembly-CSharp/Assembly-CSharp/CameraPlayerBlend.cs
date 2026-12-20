using System;
using UnityEngine;

// Token: 0x020006EE RID: 1774
[RequireComponent(typeof(AudioListener))]
public class CameraPlayerBlend : MonoBehaviour
{
	// Token: 0x060033E2 RID: 13282 RVA: 0x0016C104 File Offset: 0x0016A304
	private void Update()
	{
		Transform transform = CameraPlayerBlend.FocusTransform();
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		Vector3 vector = this.mainCamera.transform.position - (position + this.offset);
		vector = Vector3.ClampMagnitude(vector, this.MaxListenerDistance);
		base.transform.position = vector + (position + this.offset);
		base.transform.rotation = this.mainCamera.transform.rotation;
	}

	// Token: 0x060033E3 RID: 13283 RVA: 0x0016C190 File Offset: 0x0016A390
	private static Transform FocusTransform()
	{
		SpectateController instance = SpectateController.Instance;
		if (instance != null && instance.IsSpectating && instance.Target != null && instance.Target.wrapper != null)
		{
			return instance.Target.wrapper.transform;
		}
		Entity entity = (Entities.Instance != null) ? Entities.Instance.me : null;
		if (entity == null || !(entity.wrapper != null))
		{
			return null;
		}
		return entity.wrapper.transform;
	}

	// Token: 0x0400319E RID: 12702
	public Transform mainCamera;

	// Token: 0x0400319F RID: 12703
	public float MaxListenerDistance = 4f;

	// Token: 0x040031A0 RID: 12704
	private Vector3 offset = new Vector3(0f, 1.74f, 0f);
}
