using System;
using UnityEngine;

// Token: 0x020002AA RID: 682
public class CameraWaterRaycast : MonoBehaviour
{
	// Token: 0x060014E2 RID: 5346 RVA: 0x0007E28C File Offset: 0x0007C48C
	private void Start()
	{
		this.main = Camera.main;
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x0007E29C File Offset: 0x0007C49C
	private void Update()
	{
		if (RenderSettings.fog)
		{
			if (!this.isUnderwater)
			{
				if (Physics.Raycast(base.transform.position, Vector3.up, out this.hit, 15f, 1 << Layers.WATER, QueryTriggerInteraction.Collide))
				{
					WaterSampler component = this.hit.collider.gameObject.GetComponent<WaterSampler>();
					if (component != null)
					{
						this.SetFogProperties();
						RenderSettings.fogMode = component.fogMode;
						this.waterColor = component.fogColor;
						this.waterDensity = component.fogDensity;
						this.waterNearDistance = component.fogNearDistance;
						this.waterFarDistance = component.fogFarDistance;
						this.isUnderwater = true;
						this.SetFogToWater();
						return;
					}
					Renderer component2 = this.hit.collider.gameObject.GetComponent<Renderer>();
					if (component2 != null && component2.material != null && component2.material.HasProperty("_Color"))
					{
						this.SetFogProperties();
						RenderSettings.fogMode = FogMode.Linear;
						this.waterColor = component2.material.GetColor("_Color");
						this.waterDensity = 0.01f;
						this.waterNearDistance = -40f;
						this.waterFarDistance = 75f;
						this.isUnderwater = true;
						this.SetFogToWater();
						return;
					}
				}
			}
			else if (!Physics.Raycast(base.transform.position, Vector3.up, 15f, 1 << Layers.WATER, QueryTriggerInteraction.Collide))
			{
				RenderSettings.fogMode = this.fogMode;
				this.isUnderwater = false;
				this.SetFogToNormal();
			}
		}
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x0007E434 File Offset: 0x0007C634
	public void SetFogProperties()
	{
		this.fogMode = RenderSettings.fogMode;
		this.fogColor = RenderSettings.fogColor;
		this.fogDensity = RenderSettings.fogDensity;
		this.fogNearDistance = RenderSettings.fogStartDistance;
		this.fogFarDistance = RenderSettings.fogEndDistance;
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x0007E46D File Offset: 0x0007C66D
	public void SetFogToWater()
	{
		RenderSettings.fogColor = this.waterColor;
		RenderSettings.fogDensity = this.waterDensity;
		RenderSettings.fogStartDistance = this.waterNearDistance;
		RenderSettings.fogEndDistance = this.waterFarDistance;
		this.main.backgroundColor = RenderSettings.fogColor;
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x0007E4AB File Offset: 0x0007C6AB
	public void SetFogToNormal()
	{
		RenderSettings.fogColor = this.fogColor;
		RenderSettings.fogDensity = this.fogDensity;
		RenderSettings.fogStartDistance = this.fogNearDistance;
		RenderSettings.fogEndDistance = this.fogFarDistance;
		this.main.backgroundColor = RenderSettings.fogColor;
	}

	// Token: 0x04000F0C RID: 3852
	private const float RayDistance = 15f;

	// Token: 0x04000F0D RID: 3853
	private const FogMode waterModeDefault = FogMode.Linear;

	// Token: 0x04000F0E RID: 3854
	private const float waterDensityDefault = 0.01f;

	// Token: 0x04000F0F RID: 3855
	private const float waterNearDistanceDefault = -40f;

	// Token: 0x04000F10 RID: 3856
	private const float waterFarDistanceDefault = 75f;

	// Token: 0x04000F11 RID: 3857
	private FogMode fogMode;

	// Token: 0x04000F12 RID: 3858
	private Color fogColor;

	// Token: 0x04000F13 RID: 3859
	private float fogDensity;

	// Token: 0x04000F14 RID: 3860
	private float fogNearDistance;

	// Token: 0x04000F15 RID: 3861
	private float fogFarDistance;

	// Token: 0x04000F16 RID: 3862
	private Color waterColor;

	// Token: 0x04000F17 RID: 3863
	private float waterDensity;

	// Token: 0x04000F18 RID: 3864
	private float waterNearDistance;

	// Token: 0x04000F19 RID: 3865
	private float waterFarDistance;

	// Token: 0x04000F1A RID: 3866
	private bool isUnderwater;

	// Token: 0x04000F1B RID: 3867
	private RaycastHit hit;

	// Token: 0x04000F1C RID: 3868
	private Camera main;
}
