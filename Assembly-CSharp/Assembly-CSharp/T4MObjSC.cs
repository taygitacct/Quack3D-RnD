using System;
using UnityEngine;

// Token: 0x02000734 RID: 1844
[ExecuteInEditMode]
public class T4MObjSC : MonoBehaviour
{
	// Token: 0x06003526 RID: 13606 RVA: 0x00174684 File Offset: 0x00172884
	public void Awake()
	{
		if (this.Master == 1)
		{
			if (this.PlayerCamera == null && Camera.main)
			{
				this.PlayerCamera = Camera.main.transform;
			}
			else if (this.PlayerCamera == null && !Camera.main)
			{
				Camera[] array = UnityEngine.Object.FindObjectsOfType(typeof(Camera)) as Camera[];
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].GetComponent<AudioListener>())
					{
						this.PlayerCamera = array[i].transform;
					}
				}
			}
			if (this.enabledLayerCul)
			{
				this.distances[26] = this.CloseView;
				this.distances[27] = this.NormalView;
				this.distances[28] = this.FarView;
				this.distances[29] = this.BackGroundView;
				this.PlayerCamera.GetComponent<Camera>().layerCullDistances = this.distances;
			}
			if (this.EnabledLODSystem && this.ObjPosition.Length != 0 && this.Mode == 1)
			{
				if (this.ObjLodScript[0].gameObject != null)
				{
					if (this.LODbasedOnScript)
					{
						base.InvokeRepeating("LODScript", UnityEngine.Random.Range(0f, this.Interval), this.Interval);
					}
					else
					{
						base.InvokeRepeating("LODLay", UnityEngine.Random.Range(0f, this.Interval), this.Interval);
					}
				}
			}
			else if (this.EnabledLODSystem && this.ObjPosition.Length != 0 && this.Mode == 2 && this.ObjLodScript[0] != null)
			{
				for (int j = 0; j < this.ObjPosition.Length; j++)
				{
					if (this.ObjLodScript[j] != null)
					{
						if (this.LODbasedOnScript)
						{
							this.ObjLodScript[j].ActivateLODScrpt();
						}
						else
						{
							this.ObjLodScript[j].ActivateLODLay();
						}
					}
				}
			}
			if (this.enabledBillboard && this.BillboardPosition.Length != 0 && this.BillScript[0] != null)
			{
				if (this.BilBbasedOnScript)
				{
					base.InvokeRepeating("BillScrpt", UnityEngine.Random.Range(0f, this.BillInterval), this.BillInterval);
					return;
				}
				base.InvokeRepeating("BillLay", UnityEngine.Random.Range(0f, this.BillInterval), this.BillInterval);
			}
		}
	}

	// Token: 0x06003527 RID: 13607 RVA: 0x001748E0 File Offset: 0x00172AE0
	private void LateUpdate()
	{
		if (this.ActiveWind)
		{
			Color value = this.Wind * Mathf.Sin(GameTime.realtimeSinceServerStartup * this.WindFrequency);
			value.a = this.Wind.w;
			Color value2 = this.Wind * Mathf.Sin(GameTime.realtimeSinceServerStartup * this.GrassWindFrequency);
			value2.a = this.Wind.w;
			Shader.SetGlobalColor("_Wind", value);
			Shader.SetGlobalColor("_GrassWind", value2);
			Shader.SetGlobalColor("_TranslucencyColor", this.TranslucencyColor);
			Shader.SetGlobalFloat("_TranslucencyViewDependency;", 0.65f);
		}
		if (this.PlayerCamera && !Application.isPlaying && this.Master == 1)
		{
			if (this.LayerCullPreview && this.enabledLayerCul)
			{
				this.distances[26] = this.CloseView;
				this.distances[27] = this.NormalView;
				this.distances[28] = this.FarView;
				this.distances[29] = this.BackGroundView;
				this.PlayerCamera.GetComponent<Camera>().layerCullDistances = this.distances;
			}
			else
			{
				this.distances[26] = this.PlayerCamera.GetComponent<Camera>().farClipPlane;
				this.distances[27] = this.PlayerCamera.GetComponent<Camera>().farClipPlane;
				this.distances[28] = this.PlayerCamera.GetComponent<Camera>().farClipPlane;
				this.distances[29] = this.PlayerCamera.GetComponent<Camera>().farClipPlane;
				this.PlayerCamera.GetComponent<Camera>().layerCullDistances = this.distances;
			}
			if (this.LODPreview)
			{
				if (this.EnabledLODSystem && this.ObjPosition.Length != 0 && this.Mode == 1)
				{
					if (this.ObjLodScript[0].gameObject != null)
					{
						if (this.LODbasedOnScript)
						{
							this.LODScript();
						}
						else
						{
							this.LODLay();
						}
					}
				}
				else if (this.EnabledLODSystem && this.ObjPosition.Length != 0 && this.Mode == 2 && this.ObjLodScript[0] != null)
				{
					for (int i = 0; i < this.ObjPosition.Length; i++)
					{
						if (this.ObjLodScript[i] != null)
						{
							if (this.LODbasedOnScript)
							{
								this.ObjLodScript[i].AFLODScrpt();
							}
							else
							{
								this.ObjLodScript[i].AFLODLay();
							}
						}
					}
				}
			}
			if (this.BillboardPreview && this.enabledBillboard && this.BillboardPosition.Length != 0 && this.BillScript[0] != null)
			{
				if (this.BilBbasedOnScript)
				{
					this.BillScrpt();
					return;
				}
				this.BillLay();
			}
		}
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x00174BA0 File Offset: 0x00172DA0
	private void BillScrpt()
	{
		for (int i = 0; i < this.BillboardPosition.Length; i++)
		{
			if (Vector3.Distance(this.BillboardPosition[i], this.PlayerCamera.position) <= this.BillMaxViewDistance)
			{
				if (this.BillStatus[i] != 1)
				{
					this.BillScript[i].Render.enabled = true;
					this.BillStatus[i] = 1;
				}
				if (this.Axis == 0)
				{
					this.BillScript[i].Transf.LookAt(new Vector3(this.PlayerCamera.position.x, this.BillScript[i].Transf.position.y, this.PlayerCamera.position.z), Vector3.up);
				}
				else
				{
					this.BillScript[i].Transf.LookAt(this.PlayerCamera.position, Vector3.up);
				}
			}
			else if (this.BillStatus[i] != 0 && !this.BillScript[i].Render.enabled)
			{
				this.BillScript[i].Render.enabled = false;
				this.BillStatus[i] = 0;
			}
		}
	}

	// Token: 0x06003529 RID: 13609 RVA: 0x00174CD0 File Offset: 0x00172ED0
	private void BillLay()
	{
		for (int i = 0; i < this.BillboardPosition.Length; i++)
		{
			int layer = this.BillScript[i].gameObject.layer;
			if (Vector3.Distance(this.BillboardPosition[i], this.PlayerCamera.position) <= this.distances[layer])
			{
				if (this.Axis == 0)
				{
					this.BillScript[i].Transf.LookAt(new Vector3(this.PlayerCamera.position.x, this.BillScript[i].Transf.position.y, this.PlayerCamera.position.z), Vector3.up);
				}
				else
				{
					this.BillScript[i].Transf.LookAt(this.PlayerCamera.position, Vector3.up);
				}
			}
		}
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x00174DB0 File Offset: 0x00172FB0
	private void LODScript()
	{
		if (this.OldPlayerPos == this.PlayerCamera.position)
		{
			return;
		}
		this.OldPlayerPos = this.PlayerCamera.position;
		for (int i = 0; i < this.ObjPosition.Length; i++)
		{
			float num = Vector3.Distance(new Vector3(this.ObjPosition[i].x, this.PlayerCamera.position.y, this.ObjPosition[i].z), this.PlayerCamera.position);
			if (num <= this.MaxViewDistance)
			{
				if (num < this.LOD2Start && this.ObjLodStatus[i] != 1)
				{
					this.ObjLodScript[i].LOD2.enabled = (this.ObjLodScript[i].LOD3.enabled = false);
					this.ObjLodScript[i].LOD1.enabled = true;
					this.ObjLodStatus[i] = 1;
				}
				else if (num >= this.LOD2Start && num < this.LOD3Start && this.ObjLodStatus[i] != 2)
				{
					this.ObjLodScript[i].LOD1.enabled = (this.ObjLodScript[i].LOD3.enabled = false);
					this.ObjLodScript[i].LOD2.enabled = true;
					this.ObjLodStatus[i] = 2;
				}
				else if (num >= this.LOD3Start && this.ObjLodStatus[i] != 3)
				{
					this.ObjLodScript[i].LOD2.enabled = (this.ObjLodScript[i].LOD1.enabled = false);
					this.ObjLodScript[i].LOD3.enabled = true;
					this.ObjLodStatus[i] = 3;
				}
			}
			else if (this.ObjLodStatus[i] != 0)
			{
				this.ObjLodScript[i].LOD1.enabled = (this.ObjLodScript[i].LOD2.enabled = (this.ObjLodScript[i].LOD3.enabled = false));
				this.ObjLodStatus[i] = 0;
			}
		}
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x00174FC8 File Offset: 0x001731C8
	private void LODLay()
	{
		if (this.OldPlayerPos == this.PlayerCamera.position)
		{
			return;
		}
		this.OldPlayerPos = this.PlayerCamera.position;
		for (int i = 0; i < this.ObjPosition.Length; i++)
		{
			float num = Vector3.Distance(new Vector3(this.ObjPosition[i].x, this.PlayerCamera.position.y, this.ObjPosition[i].z), this.PlayerCamera.position);
			int layer = this.ObjLodScript[i].gameObject.layer;
			if (num <= this.distances[layer] + 5f)
			{
				if (num < this.LOD2Start && this.ObjLodStatus[i] != 1)
				{
					this.ObjLodScript[i].LOD2.enabled = (this.ObjLodScript[i].LOD3.enabled = false);
					this.ObjLodScript[i].LOD1.enabled = true;
					this.ObjLodStatus[i] = 1;
				}
				else if (num >= this.LOD2Start && num < this.LOD3Start && this.ObjLodStatus[i] != 2)
				{
					this.ObjLodScript[i].LOD1.enabled = (this.ObjLodScript[i].LOD3.enabled = false);
					this.ObjLodScript[i].LOD2.enabled = true;
					this.ObjLodStatus[i] = 2;
				}
				else if (num >= this.LOD3Start && this.ObjLodStatus[i] != 3)
				{
					this.ObjLodScript[i].LOD2.enabled = (this.ObjLodScript[i].LOD1.enabled = false);
					this.ObjLodScript[i].LOD3.enabled = true;
					this.ObjLodStatus[i] = 3;
				}
			}
		}
	}

	// Token: 0x040032CE RID: 13006
	[HideInInspector]
	public string ConvertType = "";

	// Token: 0x040032CF RID: 13007
	[HideInInspector]
	public bool EnabledLODSystem = true;

	// Token: 0x040032D0 RID: 13008
	[HideInInspector]
	public Vector3[] ObjPosition;

	// Token: 0x040032D1 RID: 13009
	[HideInInspector]
	public T4MLodObjSC[] ObjLodScript;

	// Token: 0x040032D2 RID: 13010
	[HideInInspector]
	public int[] ObjLodStatus;

	// Token: 0x040032D3 RID: 13011
	[HideInInspector]
	public float MaxViewDistance = 60f;

	// Token: 0x040032D4 RID: 13012
	[HideInInspector]
	public float LOD2Start = 20f;

	// Token: 0x040032D5 RID: 13013
	[HideInInspector]
	public float LOD3Start = 40f;

	// Token: 0x040032D6 RID: 13014
	[HideInInspector]
	public float Interval = 0.5f;

	// Token: 0x040032D7 RID: 13015
	[HideInInspector]
	public Transform PlayerCamera;

	// Token: 0x040032D8 RID: 13016
	private Vector3 OldPlayerPos;

	// Token: 0x040032D9 RID: 13017
	[HideInInspector]
	public int Mode = 1;

	// Token: 0x040032DA RID: 13018
	[HideInInspector]
	public int Master;

	// Token: 0x040032DB RID: 13019
	[HideInInspector]
	public bool enabledBillboard = true;

	// Token: 0x040032DC RID: 13020
	[HideInInspector]
	public Vector3[] BillboardPosition;

	// Token: 0x040032DD RID: 13021
	[HideInInspector]
	public float BillInterval = 0.05f;

	// Token: 0x040032DE RID: 13022
	[HideInInspector]
	public int[] BillStatus;

	// Token: 0x040032DF RID: 13023
	[HideInInspector]
	public float BillMaxViewDistance = 30f;

	// Token: 0x040032E0 RID: 13024
	[HideInInspector]
	public T4MBillBObjSC[] BillScript;

	// Token: 0x040032E1 RID: 13025
	[HideInInspector]
	public bool enabledLayerCul = true;

	// Token: 0x040032E2 RID: 13026
	[HideInInspector]
	public float BackGroundView = 1000f;

	// Token: 0x040032E3 RID: 13027
	[HideInInspector]
	public float FarView = 200f;

	// Token: 0x040032E4 RID: 13028
	[HideInInspector]
	public float NormalView = 60f;

	// Token: 0x040032E5 RID: 13029
	[HideInInspector]
	public float CloseView = 30f;

	// Token: 0x040032E6 RID: 13030
	private float[] distances = new float[32];

	// Token: 0x040032E7 RID: 13031
	[HideInInspector]
	public int Axis;

	// Token: 0x040032E8 RID: 13032
	[HideInInspector]
	public bool LODbasedOnScript = true;

	// Token: 0x040032E9 RID: 13033
	[HideInInspector]
	public bool BilBbasedOnScript = true;

	// Token: 0x040032EA RID: 13034
	public Material T4MMaterial;

	// Token: 0x040032EB RID: 13035
	public MeshFilter T4MMesh;

	// Token: 0x040032EC RID: 13036
	[HideInInspector]
	public Color TranslucencyColor = new Color(0.73f, 0.85f, 0.4f, 1f);

	// Token: 0x040032ED RID: 13037
	[HideInInspector]
	public Vector4 Wind = new Vector4(0.85f, 0.075f, 0.4f, 0.5f);

	// Token: 0x040032EE RID: 13038
	[HideInInspector]
	public float WindFrequency = 0.75f;

	// Token: 0x040032EF RID: 13039
	[HideInInspector]
	public float GrassWindFrequency = 1.5f;

	// Token: 0x040032F0 RID: 13040
	[HideInInspector]
	public bool ActiveWind;

	// Token: 0x040032F1 RID: 13041
	public bool LayerCullPreview;

	// Token: 0x040032F2 RID: 13042
	public bool LODPreview;

	// Token: 0x040032F3 RID: 13043
	public bool BillboardPreview;

	// Token: 0x040032F4 RID: 13044
	public Texture2D T4MMaskTex2d;

	// Token: 0x040032F5 RID: 13045
	public Texture2D T4MMaskTexd;
}
