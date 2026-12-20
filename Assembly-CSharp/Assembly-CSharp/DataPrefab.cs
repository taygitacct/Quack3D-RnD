using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000367 RID: 871
public class DataPrefab : MonoBehaviour
{
	// Token: 0x06001D46 RID: 7494 RVA: 0x000B7174 File Offset: 0x000B5374
	private void Awake()
	{
		if (this.Environment != null)
		{
			this.environmentInstance = UnityEngine.Object.Instantiate<GameObject>(this.Environment);
			this.environmentInstance.transform.SetParent(base.transform);
		}
	}

	// Token: 0x06001D47 RID: 7495 RVA: 0x000B71AB File Offset: 0x000B53AB
	private void OnDestroy()
	{
		if (this.environmentInstance != null)
		{
			UnityEngine.Object.Destroy(this.environmentInstance);
		}
	}

	// Token: 0x04001692 RID: 5778
	public int TableID;

	// Token: 0x04001693 RID: 5779
	public int CellID = 1;

	// Token: 0x04001694 RID: 5780
	public GameObject Environment;

	// Token: 0x04001695 RID: 5781
	private GameObject environmentInstance;

	// Token: 0x04001696 RID: 5782
	public string AreaName;

	// Token: 0x04001697 RID: 5783
	public string objective;

	// Token: 0x04001698 RID: 5784
	public bool isBossRoom;

	// Token: 0x04001699 RID: 5785
	public bool previewCollider;

	// Token: 0x0400169A RID: 5786
	public string FlythroughName = string.Empty;

	// Token: 0x0400169B RID: 5787
	public float MaxCameraDistance;

	// Token: 0x0400169C RID: 5788
	public float MinCameraDistance;

	// Token: 0x0400169D RID: 5789
	public float CameraFarPlane = 2500f;

	// Token: 0x0400169E RID: 5790
	public float maxClickDistance;

	// Token: 0x0400169F RID: 5791
	[Range(0f, 2.5f)]
	public float intensity = 0.75f;

	// Token: 0x040016A0 RID: 5792
	public float focalLength = 10f;

	// Token: 0x040016A1 RID: 5793
	public float focalSize = 0.05f;

	// Token: 0x040016A2 RID: 5794
	public float aperture = 0.5f;

	// Token: 0x040016A3 RID: 5795
	public Transform ParticleGroup;

	// Token: 0x040016A4 RID: 5796
	public bool PlayOnStart;

	// Token: 0x040016A5 RID: 5797
	public bool UseCustomCulling;

	// Token: 0x040016A6 RID: 5798
	public CullingLayers CustomLayers;

	// Token: 0x040016A7 RID: 5799
	public List<BaseMachine> AutoTriggers;
}
