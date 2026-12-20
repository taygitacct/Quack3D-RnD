using System;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x020005ED RID: 1517
public static class MachineGenCollider
{
	// Token: 0x06002618 RID: 9752 RVA: 0x000DF0D4 File Offset: 0x000DD2D4
	public static bool HasConfig(JObject data)
	{
		string a = (data != null) ? ((string)data["GenColliderType"]) : null;
		return a == "Box" || a == "Sphere" || a == "Mesh";
	}

	// Token: 0x06002619 RID: 9753 RVA: 0x000DF11F File Offset: 0x000DD31F
	public static bool DisablesAsset(JObject data)
	{
		return MachineGenCollider.HasConfig(data) && MachineGenCollider.ReadBool(data, "GenColliderDisableAsset");
	}

	// Token: 0x0600261A RID: 9754 RVA: 0x000DF138 File Offset: 0x000DD338
	public static bool ReplacesTriggerVolume(JObject data)
	{
		string a = (data != null) ? ((string)data["GenColliderType"]) : null;
		return a == "Box" || a == "Sphere";
	}

	// Token: 0x0600261B RID: 9755 RVA: 0x000DF178 File Offset: 0x000DD378
	public static void Remove(GameObject root)
	{
		GenColliderMarker genColliderMarker = (root != null) ? root.GetComponent<GenColliderMarker>() : null;
		if (genColliderMarker == null)
		{
			return;
		}
		foreach (Collider collider in genColliderMarker.generated)
		{
			if (collider != null)
			{
				UnityEngine.Object.DestroyImmediate(collider);
			}
		}
		foreach (GameObject gameObject in genColliderMarker.children)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}
		foreach (GameObject gameObject2 in genColliderMarker.visualizers)
		{
			if (gameObject2 != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject2);
			}
		}
		genColliderMarker.generated.Clear();
		genColliderMarker.children.Clear();
		genColliderMarker.visualizers.Clear();
		genColliderMarker.primary = null;
		BaseMachine component = root.GetComponent<BaseMachine>();
		if (component != null)
		{
			component.preferredInteractionCollider = null;
			component.RefreshColliderCache();
			ResourceMachine resourceMachine = component as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.RefreshTriggerCache();
			}
		}
	}

	// Token: 0x0600261C RID: 9756 RVA: 0x000DF2E4 File Offset: 0x000DD4E4
	public static void Apply(GameObject root, JObject data, BaseMachine machine)
	{
		if (root == null || data == null || !MachineGenCollider.HasConfig(data))
		{
			return;
		}
		string a = (string)data["GenColliderType"];
		bool flag = machine is CollideMachine;
		bool flag2 = machine is ClickMachine;
		if (a == "Mesh" && flag)
		{
			Debug.LogWarning("GenCollider: Mesh type is not supported on collide/pressure machines (machine " + ((machine != null) ? machine.ID.ToString() : "?") + "); ignoring the generated collider config.");
			return;
		}
		MachineGenCollider.Remove(root);
		GenColliderMarker genColliderMarker = root.GetComponent<GenColliderMarker>();
		if (genColliderMarker == null)
		{
			genColliderMarker = root.AddComponent<GenColliderMarker>();
		}
		bool flag3 = flag || (flag2 && MachineGenCollider.ReadBool(data, "GenColliderIsTrigger"));
		bool convex = flag3 || MachineGenCollider.ReadBool(data, "GenColliderConvex");
		Vector3 vector = new Vector3(MachineGenCollider.ReadFloat(data, "GenColliderCenterX", 0f), MachineGenCollider.ReadFloat(data, "GenColliderCenterY", 0f), MachineGenCollider.ReadFloat(data, "GenColliderCenterZ", 0f));
		if (MachineGenCollider.ReadBool(data, "GenColliderDisableAsset"))
		{
			foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
			{
				if (!(collider == null) && !collider.gameObject.name.StartsWith("GenCollider"))
				{
					collider.enabled = false;
					UnityEngine.Object.Destroy(collider);
				}
			}
		}
		if (a == "Box")
		{
			Vector3 vector2 = new Vector3(Mathf.Max(0.01f, MachineGenCollider.ReadFloat(data, "GenColliderSizeX", 1f)), Mathf.Max(0.01f, MachineGenCollider.ReadFloat(data, "GenColliderSizeY", 1f)), Mathf.Max(0.01f, MachineGenCollider.ReadFloat(data, "GenColliderSizeZ", 1f)));
			BoxCollider boxCollider = root.AddComponent<BoxCollider>();
			boxCollider.center = vector;
			boxCollider.size = vector2;
			boxCollider.isTrigger = flag3;
			genColliderMarker.generated.Add(boxCollider);
			genColliderMarker.primary = boxCollider;
			MachineGenCollider.AddVisualizer(genColliderMarker, root.transform, machine, "p_temp_machine_visualizer_box", vector, vector2, null);
		}
		else if (a == "Sphere")
		{
			float num = Mathf.Max(0.01f, MachineGenCollider.ReadFloat(data, "GenColliderRadius", 0.5f));
			SphereCollider sphereCollider = root.AddComponent<SphereCollider>();
			sphereCollider.center = vector;
			sphereCollider.radius = num;
			sphereCollider.isTrigger = flag3;
			genColliderMarker.generated.Add(sphereCollider);
			genColliderMarker.primary = sphereCollider;
			MachineGenCollider.AddVisualizer(genColliderMarker, root.transform, machine, "p_temp_machine_visualizer", vector, Vector3.one * num * 2f, null);
		}
		else if (a == "Mesh")
		{
			foreach (MeshFilter meshFilter in root.GetComponentsInChildren<MeshFilter>(true))
			{
				if (!(meshFilter == null) && !(meshFilter.sharedMesh == null) && meshFilter.gameObject.layer != 10 && !meshFilter.gameObject.name.StartsWith("GenCollider"))
				{
					GameObject gameObject = new GameObject("GenCollider_Mesh");
					gameObject.transform.SetParent(meshFilter.transform, false);
					MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
					meshCollider.sharedMesh = meshFilter.sharedMesh;
					meshCollider.convex = convex;
					meshCollider.isTrigger = flag3;
					if (flag2)
					{
						gameObject.layer = 13;
						ClickForwarder clickForwarder = gameObject.AddComponent<ClickForwarder>();
						clickForwarder.clickParentGO = root;
						clickForwarder.iaParent = (machine as IInteractable);
					}
					else
					{
						gameObject.layer = meshFilter.gameObject.layer;
					}
					genColliderMarker.generated.Add(meshCollider);
					genColliderMarker.children.Add(gameObject);
					if (genColliderMarker.primary == null)
					{
						genColliderMarker.primary = meshCollider;
					}
					MachineGenCollider.AddVisualizer(genColliderMarker, gameObject.transform, machine, "p_temp_machine_visualizer_mesh", Vector3.zero, Vector3.one, meshFilter.sharedMesh);
				}
			}
		}
		if (machine != null && genColliderMarker.primary != null)
		{
			machine.preferredInteractionCollider = genColliderMarker.primary;
			machine.RefreshColliderCache();
			ResourceMachine resourceMachine = machine as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.RefreshTriggerCache();
			}
		}
	}

	// Token: 0x0600261D RID: 9757 RVA: 0x000DF734 File Offset: 0x000DD934
	private static void AddVisualizer(GenColliderMarker marker, Transform parent, BaseMachine machine, string prefabName, Vector3 localPos, Vector3 localScale, Mesh mesh)
	{
		GameObject gameObject = Resources.Load("UIElements/MapEditor/" + prefabName) as GameObject;
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, parent, false);
		gameObject2.name = "GenCollider_Vis";
		gameObject2.transform.localPosition = localPos;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.transform.localScale = localScale;
		gameObject2.layer = 10;
		if (mesh != null)
		{
			MeshFilter component = gameObject2.GetComponent<MeshFilter>();
			if (component != null)
			{
				component.mesh = mesh;
			}
		}
		MeshRenderer component2 = gameObject2.GetComponent<MeshRenderer>();
		if (component2 != null)
		{
			if (machine is OwnerMachine || machine is PressureMachine || machine is ResourceMachine)
			{
				component2.material = (Material)Resources.Load("UIElements/MapEditor/temp_machine_visualizer-Other");
			}
			else if (machine is CollideMachine)
			{
				component2.material = (Material)Resources.Load("UIElements/MapEditor/temp_machine_visualizer-Collide");
			}
		}
		marker.visualizers.Add(gameObject2);
	}

	// Token: 0x0600261E RID: 9758 RVA: 0x000DF834 File Offset: 0x000DDA34
	private static bool ReadBool(JObject data, string key)
	{
		JToken jtoken = (data != null) ? data[key] : null;
		if (jtoken == null || jtoken.Type == JTokenType.Null)
		{
			return false;
		}
		if (jtoken.Type == JTokenType.Boolean)
		{
			return (bool)jtoken;
		}
		if (jtoken.Type == JTokenType.String)
		{
			string a = ((string)jtoken).ToLowerInvariant();
			return a == "1" || a == "true";
		}
		return jtoken.Type == JTokenType.Integer && (int)jtoken != 0;
	}

	// Token: 0x0600261F RID: 9759 RVA: 0x000DF8B4 File Offset: 0x000DDAB4
	private static float ReadFloat(JObject data, string key, float def)
	{
		JToken jtoken = (data != null) ? data[key] : null;
		if (jtoken == null || jtoken.Type == JTokenType.Null)
		{
			return def;
		}
		float result;
		try
		{
			result = (float)jtoken;
		}
		catch
		{
			result = def;
		}
		return result;
	}

	// Token: 0x0400240B RID: 9227
	public const string MeshChildName = "GenCollider_Mesh";

	// Token: 0x0400240C RID: 9228
	public const string VisChildName = "GenCollider_Vis";

	// Token: 0x0400240D RID: 9229
	public const string ProxyName = "GenColliderGizmoProxy";
}
