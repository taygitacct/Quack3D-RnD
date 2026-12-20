using System;
using System.Collections.Generic;

// Token: 0x02000368 RID: 872
[Serializable]
public class CullingLayers
{
	// Token: 0x06001D49 RID: 7497 RVA: 0x000B7224 File Offset: 0x000B5424
	public CullingLayers()
	{
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "ENTITIES",
			Distance = 150f,
			Index = CullingLayers.ENTITIES
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "NPCS",
			Distance = 150f,
			Index = CullingLayers.NPCS
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "PHYSICS",
			Distance = 110f,
			Index = CullingLayers.PHYSICS
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "MIDDLEFAR",
			Distance = 110f,
			Index = CullingLayers.MIDDLEFAR
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "CLOSE",
			Distance = 40f,
			Index = CullingLayers.CLOSE
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "MIDDLE",
			Distance = 80f,
			Index = CullingLayers.MIDDLE
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "FAR",
			Distance = 300f,
			Index = CullingLayers.FAR
		});
		this.LayersCollectionMinimum.Add(new CustomCullingLayers
		{
			Name = "BG",
			Distance = 1000f,
			Index = CullingLayers.BG
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "ENTITIES",
			Distance = 100000f,
			Index = CullingLayers.ENTITIES
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "NPCS",
			Distance = 100000f,
			Index = CullingLayers.NPCS
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "PHYSICS",
			Distance = 100000f,
			Index = CullingLayers.PHYSICS
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "MIDDLEFAR",
			Distance = 100000f,
			Index = CullingLayers.MIDDLEFAR
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "CLOSE",
			Distance = 100000f,
			Index = CullingLayers.CLOSE
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "MIDDLE",
			Distance = 100000f,
			Index = CullingLayers.MIDDLE
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "FAR",
			Distance = 100000f,
			Index = CullingLayers.FAR
		});
		this.LayersCollectionMaximum.Add(new CustomCullingLayers
		{
			Name = "BG",
			Distance = 100000f,
			Index = CullingLayers.BG
		});
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x000B75B8 File Offset: 0x000B57B8
	public float[] OriginalDistances()
	{
		float[] array = new float[32];
		array[CullingLayers.ENTITIES] = 150f;
		array[CullingLayers.NPCS] = 150f;
		array[CullingLayers.PHYSICS] = 110f;
		array[CullingLayers.MIDDLEFAR] = 110f;
		array[CullingLayers.CLOSE] = 40f;
		array[CullingLayers.MIDDLE] = 80f;
		array[CullingLayers.FAR] = 300f;
		array[CullingLayers.BG] = 1000f;
		return array;
	}

	// Token: 0x06001D4B RID: 7499 RVA: 0x000B762C File Offset: 0x000B582C
	public float[] CullDistanceMin()
	{
		float[] array = new float[32];
		foreach (CustomCullingLayers customCullingLayers in this.LayersCollectionMinimum)
		{
			array[customCullingLayers.Index] = customCullingLayers.Distance;
		}
		return array;
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x000B7690 File Offset: 0x000B5890
	public float[] CullDistanceMax()
	{
		float[] array = new float[32];
		foreach (CustomCullingLayers customCullingLayers in this.LayersCollectionMaximum)
		{
			array[customCullingLayers.Index] = customCullingLayers.Distance;
		}
		return array;
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x000B76F4 File Offset: 0x000B58F4
	public void SetVal(int index, float dist)
	{
		CustomCullingLayers customCullingLayers = this.LayersCollectionMinimum.Find((CustomCullingLayers x) => x.Index == index);
		if (customCullingLayers != null)
		{
			customCullingLayers.Distance = dist;
		}
	}

	// Token: 0x040016A8 RID: 5800
	public float _ENTITIES = 150f;

	// Token: 0x040016A9 RID: 5801
	public float _NPCS = 150f;

	// Token: 0x040016AA RID: 5802
	public float _PHYSICS = 110f;

	// Token: 0x040016AB RID: 5803
	public float _MIDDLEFAR = 110f;

	// Token: 0x040016AC RID: 5804
	public float _CLOSE = 40f;

	// Token: 0x040016AD RID: 5805
	public float _MIDDLE = 80f;

	// Token: 0x040016AE RID: 5806
	public float _FAR = 300f;

	// Token: 0x040016AF RID: 5807
	public float _BG = 1000f;

	// Token: 0x040016B0 RID: 5808
	public static int DEFAULT = 0;

	// Token: 0x040016B1 RID: 5809
	public static int PLAYER = 8;

	// Token: 0x040016B2 RID: 5810
	public static int ENTITIES = 9;

	// Token: 0x040016B3 RID: 5811
	public static int TRIGGERS = 10;

	// Token: 0x040016B4 RID: 5812
	public static int TERRAIN = 11;

	// Token: 0x040016B5 RID: 5813
	public static int NPCS = 12;

	// Token: 0x040016B6 RID: 5814
	public static int CLICKIES = 13;

	// Token: 0x040016B7 RID: 5815
	public static int CUTSCENE = 15;

	// Token: 0x040016B8 RID: 5816
	public static int PHYSICS = 24;

	// Token: 0x040016B9 RID: 5817
	public static int MIDDLEFAR = 25;

	// Token: 0x040016BA RID: 5818
	public static int CLOSE = 26;

	// Token: 0x040016BB RID: 5819
	public static int MIDDLE = 27;

	// Token: 0x040016BC RID: 5820
	public static int FAR = 28;

	// Token: 0x040016BD RID: 5821
	public static int BG = 29;

	// Token: 0x040016BE RID: 5822
	public List<CustomCullingLayers> LayersCollectionMinimum = new List<CustomCullingLayers>();

	// Token: 0x040016BF RID: 5823
	public List<CustomCullingLayers> LayersCollectionMaximum = new List<CustomCullingLayers>();
}
