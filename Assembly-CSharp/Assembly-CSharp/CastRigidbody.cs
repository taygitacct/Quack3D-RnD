using System;
using UnityEngine;

// Token: 0x020006EF RID: 1775
public static class CastRigidbody
{
	// Token: 0x060033E5 RID: 13285 RVA: 0x0016C240 File Offset: 0x0016A440
	public static void Cast(Vector2 screenPoint, Rigidbody rb, Vector3 clickOffset)
	{
		Camera cam = Game.Instance.cam;
		CameraController camController = Game.Instance.camController;
		cam.depthTextureMode = DepthTextureMode.Depth;
		if (cam == null)
		{
			return;
		}
		Ray ray = cam.ScreenPointToRay(screenPoint);
		Vector3 position = rb.gameObject.transform.position;
		rb.gameObject.transform.position = Vector3.zero;
		Bounds bounds = default(Bounds);
		foreach (Collider collider in rb.gameObject.GetComponentsInChildren<Collider>())
		{
			if (!collider.isTrigger)
			{
				bounds.Encapsulate(collider.bounds);
			}
		}
		ray.origin -= clickOffset;
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 200f, CastRigidbody.PLACEMENT_LAYERS) && raycastHit.distance < bounds.size.magnitude)
		{
			rb.gameObject.transform.position = position;
		}
		ray.origin += ray.direction.normalized * bounds.extents.magnitude;
		rb.gameObject.transform.position = ray.origin;
		rb.gameObject.SetActive(true);
		if (rb.SweepTest(ray.direction, out raycastHit, 300f, QueryTriggerInteraction.Ignore))
		{
			rb.gameObject.transform.position = ray.GetPoint(raycastHit.distance);
			return;
		}
		rb.gameObject.transform.position = position;
		Debug.LogWarning("Prev pos");
	}

	// Token: 0x040031A1 RID: 12705
	private static int PLACEMENT_LAYERS = Layers.DEFAULT | Layers.CLOSE | Layers.MIDDLE | Layers.MIDDLEFAR | Layers.FAR | Layers.TERRAIN;
}
