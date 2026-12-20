using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000064 RID: 100
public class PrefabLightmapData : MonoBehaviour
{
	// Token: 0x06000260 RID: 608 RVA: 0x0000FB70 File Offset: 0x0000DD70
	private void Awake()
	{
		RenderSettings.fog = this.fog;
		RenderSettings.fogColor = this.fogColor;
		RenderSettings.fogDensity = this.fogDensity;
		RenderSettings.fogEndDistance = this.fogEndDistance;
		RenderSettings.fogMode = this.fogMode;
		RenderSettings.fogStartDistance = this.fogStartDistance;
		if ((this.m_RendererInfo == null || this.m_RendererInfo.Length == 0) && (this.m_TerrainInfo == null || this.m_TerrainInfo.Length == 0))
		{
			return;
		}
		this.ApplyLightmaps();
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000FBE8 File Offset: 0x0000DDE8
	private void ApplyLightmaps()
	{
		LightmapData[] lightmaps = LightmapSettings.lightmaps;
		LightmapData[] array = new LightmapData[lightmaps.Length + this.m_Lightmaps.Length];
		lightmaps.CopyTo(array, 0);
		for (int i = 0; i < this.m_Lightmaps.Length; i++)
		{
			array[i + lightmaps.Length] = new LightmapData();
			array[i + lightmaps.Length].lightmapColor = this.m_Lightmaps[i];
		}
		if (this.m_RendererInfo != null)
		{
			PrefabLightmapData.ApplyRendererInfo(this.m_RendererInfo, lightmaps.Length);
		}
		if (this.m_TerrainInfo != null)
		{
			PrefabLightmapData.ApplyTerrainInfo(this.m_TerrainInfo, lightmaps.Length);
		}
		LightmapSettings.lightmaps = array;
		LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000FC80 File Offset: 0x0000DE80
	private static void ApplyRendererInfo(PrefabLightmapData.RendererInfo[] infos, int lightmapOffsetIndex)
	{
		for (int i = 0; i < infos.Length; i++)
		{
			PrefabLightmapData.RendererInfo rendererInfo = infos[i];
			if (rendererInfo.renderer == null)
			{
				Debug.LogError("Renderer is null at index: " + i.ToString());
			}
			else
			{
				rendererInfo.renderer.lightmapIndex = rendererInfo.lightmapIndex + lightmapOffsetIndex;
				rendererInfo.renderer.lightmapScaleOffset = rendererInfo.lightmapOffsetScale;
				rendererInfo.renderer.shadowCastingMode = ShadowCastingMode.Off;
			}
		}
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000FCFC File Offset: 0x0000DEFC
	private static void ApplyTerrainInfo(PrefabLightmapData.TerrainInfo[] infos, int lightmapOffsetIndex)
	{
		for (int i = 0; i < infos.Length; i++)
		{
			try
			{
				PrefabLightmapData.TerrainInfo terrainInfo = infos[i];
				terrainInfo.terrain.lightmapIndex = terrainInfo.lightmapIndex + lightmapOffsetIndex;
				terrainInfo.terrain.lightmapScaleOffset = terrainInfo.lightmapOffsetScale;
				terrainInfo.terrain.shadowCastingMode = ShadowCastingMode.Off;
			}
			catch (Exception ex)
			{
				Debug.LogError("index: " + i.ToString() + " " + ex.ToString());
			}
		}
	}

	// Token: 0x040001D8 RID: 472
	[HideInInspector]
	public PrefabLightmapData.RendererInfo[] m_RendererInfo;

	// Token: 0x040001D9 RID: 473
	[HideInInspector]
	public PrefabLightmapData.TerrainInfo[] m_TerrainInfo;

	// Token: 0x040001DA RID: 474
	[HideInInspector]
	public Texture2D[] m_Lightmaps;

	// Token: 0x040001DB RID: 475
	public bool fog;

	// Token: 0x040001DC RID: 476
	public Color fogColor;

	// Token: 0x040001DD RID: 477
	public float fogDensity;

	// Token: 0x040001DE RID: 478
	public float fogEndDistance;

	// Token: 0x040001DF RID: 479
	public FogMode fogMode;

	// Token: 0x040001E0 RID: 480
	public float fogStartDistance;

	// Token: 0x02000903 RID: 2307
	[Serializable]
	public struct RendererInfo
	{
		// Token: 0x04003BAC RID: 15276
		public Renderer renderer;

		// Token: 0x04003BAD RID: 15277
		public int lightmapIndex;

		// Token: 0x04003BAE RID: 15278
		public Vector4 lightmapOffsetScale;
	}

	// Token: 0x02000904 RID: 2308
	[Serializable]
	public struct TerrainInfo
	{
		// Token: 0x04003BAF RID: 15279
		public Terrain terrain;

		// Token: 0x04003BB0 RID: 15280
		public int lightmapIndex;

		// Token: 0x04003BB1 RID: 15281
		public Vector4 lightmapOffsetScale;
	}
}
