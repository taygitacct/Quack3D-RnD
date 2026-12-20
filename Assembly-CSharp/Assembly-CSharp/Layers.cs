using System;

// Token: 0x02000313 RID: 787
public static class Layers
{
	// Token: 0x06001A00 RID: 6656 RVA: 0x000A535C File Offset: 0x000A355C
	static Layers()
	{
		Layers.MinCullDistances[Layers.OTHER_PLAYERS] = 150f;
		Layers.MinCullDistances[Layers.NPCS] = 150f;
		Layers.MinCullDistances[Layers.PHYSICS] = 150f;
		Layers.MinCullDistances[Layers.MIDDLEFAR] = 150f;
		Layers.MinCullDistances[Layers.CLOSE] = 40f;
		Layers.MinCullDistances[Layers.MIDDLE] = 80f;
		Layers.MinCullDistances[Layers.FAR] = 300f;
		Layers.MinCullDistances[Layers.BG] = 1000f;
		Layers.MinCullDistances[Layers.TRIGGERS] = 75f;
		Layers.MaxCullDistances[Layers.OTHER_PLAYERS] = 100000f;
		Layers.MaxCullDistances[Layers.NPCS] = 100000f;
		Layers.MaxCullDistances[Layers.PHYSICS] = 100000f;
		Layers.MaxCullDistances[Layers.MIDDLEFAR] = 100000f;
		Layers.MaxCullDistances[Layers.CLOSE] = 100000f;
		Layers.MaxCullDistances[Layers.MIDDLE] = 100000f;
		Layers.MaxCullDistances[Layers.FAR] = 100000f;
		Layers.MaxCullDistances[Layers.BG] = 100000f;
		Layers.MaxCullDistances[Layers.TRIGGERS] = 100000f;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.DEFAULT;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.WATER;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.TERRAIN;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.FAR;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.MIDDLEFAR;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.MIDDLE;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.CLOSE;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.BG;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.CLICKIES;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.INVIZ_WALL;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.SELECTIONCAMERA;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.SPAWNEDITOR;
		Layers.LAYER_MASK_MOUSECLICK |= 1 << Layers.UI3D;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.DEFAULT;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.TERRAIN;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.FAR;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.MIDDLEFAR;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.MIDDLE;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.CLOSE;
		Layers.LAYER_MASK_OCCLUDERS |= 1 << Layers.BG;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.DEFAULT;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.TERRAIN;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.FAR;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.MIDDLEFAR;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.MIDDLE;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.CLOSE;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.BG;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.INVIZ_WALL;
		Layers.MASK_GROUNDTRACK |= 1 << Layers.INVIZ_WALL_CLICK_THROUGH;
		Layers.MASK_GROUNDTRACK_LOOT = Layers.MASK_GROUNDTRACK;
		Layers.MASK_GROUNDTRACK_LOOT |= 1 << Layers.WATER;
		Layers.MASK_GROUNDTRACK_LOOT |= 1 << Layers.SNOW;
		Layers.MASK_LOS |= 1 << Layers.DEFAULT;
		Layers.MASK_LOS |= 1 << Layers.TERRAIN;
		Layers.MASK_LOS |= 1 << Layers.FAR;
		Layers.MASK_LOS |= 1 << Layers.MIDDLEFAR;
		Layers.MASK_LOS |= 1 << Layers.MIDDLE;
		Layers.MASK_LOS |= 1 << Layers.BG;
		Layers.MASK_LOS |= 1 << Layers.INVIZ_WALL;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.WATER;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.PLAYER_ME;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.OTHER_PLAYERS;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.NPCS;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.TRIGGERS;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.CLICKIES;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.INVIZ_WALL;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.INVIZ_WALL_CLICK_THROUGH;
		Layers.MASK_CAMERACOLLISION |= 1 << Layers.SELECTIONCAMERA;
		Layers.MASK_CAMERACOLLISION = ~Layers.MASK_CAMERACOLLISION;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.DEFAULT;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.WATER;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.TERRAIN;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.FAR;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.MIDDLE;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.MIDDLEFAR;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.CLOSE;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.NPCS;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.BG;
		Layers.MASK_FLYTHROUGH |= 1 << Layers.SNOW;
		Layers.MASK_NAMEPLATE |= 1 << Layers.INVIZ_WALL;
		Layers.MASK_NAMEPLATE |= 1 << Layers.INVIZ_WALL_CLICK_THROUGH;
		Layers.MASK_NAMEPLATE |= 1 << Layers.TRIGGERS;
		Layers.MASK_NAMEPLATE |= 1 << Layers.CLICKIES;
		Layers.MASK_NAMEPLATE |= 1 << Layers.NPCS;
		Layers.MASK_NAMEPLATE = ~Layers.MASK_NAMEPLATE;
		Layers.MASK_MY_NAMEPLATE |= 1 << Layers.INVIZ_WALL;
		Layers.MASK_MY_NAMEPLATE |= 1 << Layers.INVIZ_WALL_CLICK_THROUGH;
		Layers.MASK_MY_NAMEPLATE |= 1 << Layers.TRIGGERS;
		Layers.MASK_MY_NAMEPLATE |= 1 << Layers.CLICKIES;
		Layers.MASK_MY_NAMEPLATE |= 1 << Layers.NPCS;
		Layers.MASK_MY_NAMEPLATE |= 1 << Layers.PLAYER_ME;
		Layers.MASK_MY_NAMEPLATE = ~Layers.MASK_MY_NAMEPLATE;
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x000A5B40 File Offset: 0x000A3D40
	public static int GetCam(int i)
	{
		return 1 | 1 << Layers.DEFAULT | 1 << Layers.WATER | 1 << Layers.TERRAIN | 1 << Layers.FAR | 1 << Layers.MIDDLE | 1 << Layers.MIDDLEFAR | 1 << Layers.CLOSE | 1 << Layers.BG | 1 << Layers.PLAYER_ME | 1 << Layers.OTHER_PLAYERS | 1 << Layers.NPCS;
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x000A5BC8 File Offset: 0x000A3DC8
	public static int GetCutsceneMask(int i)
	{
		int num = 0;
		num |= 1 << Layers.DEFAULT;
		num |= 1 << Layers.WATER;
		num |= 1 << Layers.TERRAIN;
		num |= 1 << Layers.FAR;
		num |= 1 << Layers.MIDDLE;
		num |= 1 << Layers.MIDDLEFAR;
		num |= 1 << Layers.CLOSE;
		num |= 1 << Layers.BG;
		num |= 1 << Layers.SNOW;
		num |= 1 << Layers.SCREENTRANSITIONS;
		switch (i)
		{
		case 0:
			num |= 1 << Layers.CUTSCENE;
			break;
		case 1:
			num |= 1 << Layers.PLAYER_ME;
			num |= 1 << Layers.CUTSCENE;
			break;
		case 3:
			num |= 1 << Layers.PLAYER_ME;
			num |= 1 << Layers.CUTSCENE;
			num |= 1 << Layers.OTHER_PLAYERS;
			break;
		case 4:
			num |= 1 << Layers.PLAYER_ME;
			num |= 1 << Layers.CUTSCENE;
			num |= 1 << Layers.OTHER_PLAYERS;
			num |= 1 << Layers.NPCS;
			break;
		case 5:
			num |= 1 << Layers.NPCS;
			num |= 1 << Layers.CUTSCENE;
			num |= 1 << Layers.OTHER_PLAYERS;
			break;
		case 6:
			num |= 1 << Layers.PLAYER_ME;
			num |= 1 << Layers.CUTSCENE;
			num |= 1 << Layers.NPCS;
			break;
		case 7:
			num |= 1 << Layers.OTHER_PLAYERS;
			num |= 1 << Layers.NPCS;
			break;
		}
		return num;
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x000A5D84 File Offset: 0x000A3F84
	public static float[] GetAdjustedCullDistances(float[] cullDistanceMin, float[] cullDistanceMax)
	{
		int num;
		if ((num = SettingsManager.DrawDistance) >= 4)
		{
			num = 10;
		}
		float[] array = new float[32];
		array[Layers.CLOSE] = cullDistanceMin[Layers.CLOSE] + (float)(num * 10);
		array[Layers.MIDDLE] = cullDistanceMin[Layers.MIDDLE] + (float)(num * 20);
		array[Layers.OTHER_PLAYERS] = cullDistanceMin[Layers.OTHER_PLAYERS] + (float)(num * 30);
		array[Layers.NPCS] = cullDistanceMin[Layers.NPCS] + (float)(num * 30);
		array[Layers.PHYSICS] = cullDistanceMin[Layers.PHYSICS] + (float)(num * 30);
		array[Layers.MIDDLEFAR] = cullDistanceMin[Layers.MIDDLEFAR] + (float)(num * 30);
		array[Layers.FAR] = cullDistanceMin[Layers.FAR] + (float)(num * 30);
		array[Layers.BG] = cullDistanceMin[Layers.BG] + (float)(num * 30);
		array[Layers.TRIGGERS] = cullDistanceMin[Layers.TRIGGERS] + (float)(num * 30);
		array[Layers.CLOSE] = ((array[Layers.CLOSE] > cullDistanceMax[Layers.CLOSE]) ? cullDistanceMax[Layers.CLOSE] : array[Layers.CLOSE]);
		array[Layers.MIDDLE] = ((array[Layers.MIDDLE] > cullDistanceMax[Layers.MIDDLE]) ? cullDistanceMax[Layers.MIDDLE] : array[Layers.MIDDLE]);
		array[Layers.OTHER_PLAYERS] = ((array[Layers.OTHER_PLAYERS] > cullDistanceMax[Layers.OTHER_PLAYERS]) ? cullDistanceMax[Layers.OTHER_PLAYERS] : array[Layers.OTHER_PLAYERS]);
		array[Layers.NPCS] = ((array[Layers.NPCS] > cullDistanceMax[Layers.NPCS]) ? cullDistanceMax[Layers.NPCS] : array[Layers.NPCS]);
		array[Layers.PHYSICS] = ((array[Layers.PHYSICS] > cullDistanceMax[Layers.PHYSICS]) ? cullDistanceMax[Layers.PHYSICS] : array[Layers.PHYSICS]);
		array[Layers.MIDDLEFAR] = ((array[Layers.MIDDLEFAR] > cullDistanceMax[Layers.MIDDLEFAR]) ? cullDistanceMax[Layers.MIDDLEFAR] : array[Layers.MIDDLEFAR]);
		array[Layers.FAR] = ((array[Layers.FAR] > cullDistanceMax[Layers.FAR]) ? cullDistanceMax[Layers.FAR] : array[Layers.FAR]);
		array[Layers.BG] = ((array[Layers.BG] > cullDistanceMax[Layers.BG]) ? cullDistanceMax[Layers.BG] : array[Layers.BG]);
		array[Layers.TRIGGERS] = ((array[Layers.TRIGGERS] > cullDistanceMax[Layers.TRIGGERS]) ? cullDistanceMax[Layers.TRIGGERS] : array[Layers.TRIGGERS]);
		return array;
	}

	// Token: 0x04001385 RID: 4997
	public static int DEFAULT = 0;

	// Token: 0x04001386 RID: 4998
	public static int WATER = 4;

	// Token: 0x04001387 RID: 4999
	public static int UI = 5;

	// Token: 0x04001388 RID: 5000
	public static int UIORTHO = 7;

	// Token: 0x04001389 RID: 5001
	public static int PLAYER_ME = 8;

	// Token: 0x0400138A RID: 5002
	public static int OTHER_PLAYERS = 9;

	// Token: 0x0400138B RID: 5003
	public static int TRIGGERS = 10;

	// Token: 0x0400138C RID: 5004
	public static int TERRAIN = 11;

	// Token: 0x0400138D RID: 5005
	public static int NPCS = 12;

	// Token: 0x0400138E RID: 5006
	public static int CLICKIES = 13;

	// Token: 0x0400138F RID: 5007
	public static int CUTSCENE = 15;

	// Token: 0x04001390 RID: 5008
	public static int SCREENTRANSITIONS = 16;

	// Token: 0x04001391 RID: 5009
	public static int SELECTIONCAMERA = 17;

	// Token: 0x04001392 RID: 5010
	public static int INVIZ_WALL_CLICK_THROUGH = 18;

	// Token: 0x04001393 RID: 5011
	public static int UI3D = 19;

	// Token: 0x04001394 RID: 5012
	public static int SPAWNEDITOR = 20;

	// Token: 0x04001395 RID: 5013
	public static int SNOW = 22;

	// Token: 0x04001396 RID: 5014
	public static int INVIZ_WALL = 23;

	// Token: 0x04001397 RID: 5015
	public static int PHYSICS = 24;

	// Token: 0x04001398 RID: 5016
	public static int MIDDLEFAR = 25;

	// Token: 0x04001399 RID: 5017
	public static int CLOSE = 26;

	// Token: 0x0400139A RID: 5018
	public static int MIDDLE = 27;

	// Token: 0x0400139B RID: 5019
	public static int FAR = 28;

	// Token: 0x0400139C RID: 5020
	public static int BG = 29;

	// Token: 0x0400139D RID: 5021
	public static int NGUI = 30;

	// Token: 0x0400139E RID: 5022
	public static float[] MinCullDistances = new float[32];

	// Token: 0x0400139F RID: 5023
	public static float[] MaxCullDistances = new float[32];

	// Token: 0x040013A0 RID: 5024
	public static int LAYER_MASK_MOUSECLICK = 0;

	// Token: 0x040013A1 RID: 5025
	public static int LAYER_MASK_OCCLUDERS = 0;

	// Token: 0x040013A2 RID: 5026
	public static int MASK_GROUNDTRACK = 0;

	// Token: 0x040013A3 RID: 5027
	public static int MASK_GROUNDTRACK_LOOT = 0;

	// Token: 0x040013A4 RID: 5028
	public static int MASK_LOS = 0;

	// Token: 0x040013A5 RID: 5029
	public static int MASK_CAMERACOLLISION = 0;

	// Token: 0x040013A6 RID: 5030
	public static int MASK_FLYTHROUGH = 0;

	// Token: 0x040013A7 RID: 5031
	public static int MASK_NAMEPLATE = 0;

	// Token: 0x040013A8 RID: 5032
	public static int MASK_MY_NAMEPLATE = 0;
}
