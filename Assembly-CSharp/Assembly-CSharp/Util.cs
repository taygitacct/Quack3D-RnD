using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Token: 0x02000727 RID: 1831
public static class Util
{
	// Token: 0x060034C5 RID: 13509 RVA: 0x00171F8C File Offset: 0x0017018C
	public static bool BitGet(long num, int index)
	{
		return (num & 1L << index - 1) != 0L;
	}

	// Token: 0x060034C6 RID: 13510 RVA: 0x00171F9D File Offset: 0x0017019D
	public static long BitSet(long num, int index)
	{
		num |= 1L << index - 1;
		return num;
	}

	// Token: 0x060034C7 RID: 13511 RVA: 0x00171FAD File Offset: 0x001701AD
	public static long BitClear(long num, int index)
	{
		num &= ~(1L << index - 1);
		return num;
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x00171FC0 File Offset: 0x001701C0
	public static void trace(string sender, object message)
	{
		string str = message.ToString();
		Debug.Log("> " + sender + ": " + str);
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x00171FEC File Offset: 0x001701EC
	public static TValue Find<TKey, TValue>(this Dictionary<TKey, TValue> source, TKey key)
	{
		TValue result;
		source.TryGetValue(key, out result);
		return result;
	}

	// Token: 0x060034CA RID: 13514 RVA: 0x00172004 File Offset: 0x00170204
	public static string ReplaceAt(this string input, int index, char newChar)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		char[] array = input.ToCharArray();
		array[index] = newChar;
		return new string(array);
	}

	// Token: 0x060034CB RID: 13515 RVA: 0x00172024 File Offset: 0x00170224
	public static string RemoveExtension(this string fileName)
	{
		string result = string.Copy(fileName);
		int num = fileName.LastIndexOf(".");
		if (num >= 0)
		{
			result = fileName.Substring(0, num);
		}
		return result;
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x00172054 File Offset: 0x00170254
	public static string ToTitleCase(this string stringToConvert)
	{
		string text = stringToConvert[0].ToString();
		if (stringToConvert.Length <= 0)
		{
			return stringToConvert;
		}
		return text.ToUpper() + stringToConvert.Substring(1);
	}

	// Token: 0x060034CD RID: 13517 RVA: 0x0017208E File Offset: 0x0017028E
	public static Vector3 Round(this Vector3 v)
	{
		return new Vector3(Mathf.Round(v.x), Mathf.Round(v.y), Mathf.Round(v.z));
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x001720B8 File Offset: 0x001702B8
	public static Color32 ToColor32(this int value)
	{
		return new Color32
		{
			r = (byte)(255 & value >> 24),
			g = (byte)(255 & value >> 16),
			b = (byte)(255 & value >> 8),
			a = (byte)(255 & value)
		};
	}

	// Token: 0x060034CF RID: 13519 RVA: 0x00172114 File Offset: 0x00170314
	public static Color32 ToColor32(this string hex)
	{
		int num;
		if ((hex.Length != 6 && hex.Length != 8) || !int.TryParse(hex, NumberStyles.HexNumber, null, out num))
		{
			throw new NotSupportedException(hex);
		}
		if (hex.Length == 6)
		{
			num = (num << 8) + 255;
		}
		return num.ToColor32();
	}

	// Token: 0x060034D0 RID: 13520 RVA: 0x00172163 File Offset: 0x00170363
	public static string GetPath(this Transform current)
	{
		if (current.parent == null)
		{
			return "/" + current.name;
		}
		return current.parent.GetPath() + "/" + current.name;
	}

	// Token: 0x060034D1 RID: 13521 RVA: 0x0017219F File Offset: 0x0017039F
	public static bool InHierarchy(this Transform current, Transform tform)
	{
		while (!(current == tform))
		{
			current = current.parent;
			if (!(current != null))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060034D2 RID: 13522 RVA: 0x001721BE File Offset: 0x001703BE
	public static string GetPath(this Component component)
	{
		return component.transform.GetPath() + " - " + component.GetType().ToString();
	}

	// Token: 0x060034D3 RID: 13523 RVA: 0x001721E0 File Offset: 0x001703E0
	public static T GetComponentInParents<T>(this GameObject go) where T : Component
	{
		if (go == null)
		{
			return default(T);
		}
		object obj = go.GetComponent<T>();
		if (obj == null)
		{
			Transform parent = go.transform.parent;
			while (parent != null && obj == null)
			{
				obj = parent.gameObject.GetComponent<T>();
				parent = parent.parent;
			}
		}
		return (T)((object)obj);
	}

	// Token: 0x060034D4 RID: 13524 RVA: 0x00172247 File Offset: 0x00170447
	public static float Angle2D(this Vector3 a)
	{
		return Mathf.Atan2(a.x, a.z) * 57.29578f;
	}

	// Token: 0x060034D5 RID: 13525 RVA: 0x00172260 File Offset: 0x00170460
	public static T[] GetComponentsInChildrenNonRecursive<T>(this GameObject go, bool includeInactive = false) where T : Component
	{
		if (go == null)
		{
			return null;
		}
		List<T> list = new List<T>();
		foreach (object obj in go.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.activeSelf)
			{
				T component = transform.GetComponent<T>();
				if (component != null)
				{
					list.Add(component);
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x060034D6 RID: 13526 RVA: 0x001722F8 File Offset: 0x001704F8
	public static List<Transform> GetAllChildren(this Transform parent)
	{
		List<Transform> list = new List<Transform>();
		foreach (object obj in parent)
		{
			Transform item = (Transform)obj;
			list.Add(item);
		}
		return list;
	}

	// Token: 0x060034D7 RID: 13527 RVA: 0x00172354 File Offset: 0x00170554
	public static bool HasAnimatorState(this Animator animator, string animState)
	{
		for (int i = 0; i < animator.layerCount; i++)
		{
			if (animator.HasState(i, Animator.StringToHash(animState)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060034D8 RID: 13528 RVA: 0x00172384 File Offset: 0x00170584
	private static Bounds _getMeshBounds(GameObject go, ref Bounds bounds)
	{
		foreach (object obj in go.transform)
		{
			Util._getMeshBounds(((Transform)obj).gameObject, ref bounds);
		}
		MeshRenderer component = go.GetComponent<MeshRenderer>();
		if (component != null)
		{
			bounds.Encapsulate(component.bounds);
		}
		Collider component2 = go.GetComponent<Collider>();
		if (component2 != null && !component2.isTrigger)
		{
			bounds.Encapsulate(component2.bounds);
		}
		return bounds;
	}

	// Token: 0x060034D9 RID: 13529 RVA: 0x00172428 File Offset: 0x00170628
	public static Bounds GetMeshBounds(GameObject go)
	{
		Bounds bounds = new Bounds(go.transform.position, Vector3.zero);
		return Util._getMeshBounds(go, ref bounds);
	}

	// Token: 0x060034DA RID: 13530 RVA: 0x00172454 File Offset: 0x00170654
	public static void calculateMeshTangents(Mesh mesh)
	{
		int[] triangles = mesh.triangles;
		Vector3[] vertices = mesh.vertices;
		Vector2[] uv = mesh.uv;
		Vector3[] normals = mesh.normals;
		int num = triangles.Length;
		int num2 = vertices.Length;
		Vector3[] array = new Vector3[num2];
		Vector3[] array2 = new Vector3[num2];
		Vector4[] array3 = new Vector4[num2];
		for (long num3 = 0L; num3 < (long)num; num3 += 3L)
		{
			long num4 = (long)triangles[(int)(checked((IntPtr)num3))];
			long num5 = (long)triangles[(int)(checked((IntPtr)(unchecked(num3 + 1L))))];
			long num6 = (long)triangles[(int)(checked((IntPtr)(unchecked(num3 + 2L))))];
			Vector3 vector;
			Vector3 vector2;
			Vector3 vector3;
			Vector3 vector4;
			Vector3 vector5;
			Vector3 vector6;
			checked
			{
				vector = vertices[(int)((IntPtr)num4)];
				vector2 = vertices[(int)((IntPtr)num5)];
				vector3 = vertices[(int)((IntPtr)num6)];
				vector4 = uv[(int)((IntPtr)num4)];
				vector5 = uv[(int)((IntPtr)num5)];
				vector6 = uv[(int)((IntPtr)num6)];
			}
			float num7 = vector2.x - vector.x;
			float num8 = vector3.x - vector.x;
			float num9 = vector2.y - vector.y;
			float num10 = vector3.y - vector.y;
			float num11 = vector2.z - vector.z;
			float num12 = vector3.z - vector.z;
			float num13 = vector5.x - vector4.x;
			float num14 = vector6.x - vector4.x;
			float num15 = vector5.y - vector4.y;
			float num16 = vector6.y - vector4.y;
			float num17 = 1f / (num13 * num16 - num14 * num15);
			Vector3 b = new Vector3((num16 * num7 - num15 * num8) * num17, (num16 * num9 - num15 * num10) * num17, (num16 * num11 - num15 * num12) * num17);
			Vector3 b2 = new Vector3((num13 * num8 - num14 * num7) * num17, (num13 * num10 - num14 * num9) * num17, (num13 * num12 - num14 * num11) * num17);
			checked
			{
				array[(int)((IntPtr)num4)] += b;
				array[(int)((IntPtr)num5)] += b;
				array[(int)((IntPtr)num6)] += b;
				array2[(int)((IntPtr)num4)] += b2;
				array2[(int)((IntPtr)num5)] += b2;
				array2[(int)((IntPtr)num6)] += b2;
			}
		}
		for (long num3 = 0L; num3 < (long)num2; num3 += 1L)
		{
			checked
			{
				Vector3 lhs = normals[(int)((IntPtr)num3)];
				Vector3 vector7 = array[(int)((IntPtr)num3)];
				Vector3.OrthoNormalize(ref lhs, ref vector7);
				array3[(int)((IntPtr)num3)].x = vector7.x;
				array3[(int)((IntPtr)num3)].y = vector7.y;
				array3[(int)((IntPtr)num3)].z = vector7.z;
				array3[(int)((IntPtr)num3)].w = ((Vector3.Dot(Vector3.Cross(lhs, vector7), array2[(int)((IntPtr)num3)]) < 0f) ? -1f : 1f);
			}
		}
		mesh.tangents = array3;
	}

	// Token: 0x060034DB RID: 13531 RVA: 0x001727B8 File Offset: 0x001709B8
	public static float OldSignedAngleBetween(Vector3 a, Vector3 b, Vector3 n)
	{
		float num = Vector3.Angle(a, b);
		float num2 = Mathf.Sign(Vector3.Dot(n, Vector3.Cross(a, b)));
		return num * num2;
	}

	// Token: 0x060034DC RID: 13532 RVA: 0x001727E1 File Offset: 0x001709E1
	public static float SignedAngleBetween(Vector3 v1, Vector3 v2, Vector3 n)
	{
		return Mathf.Atan2(Vector3.Dot(n, Vector3.Cross(v1, v2)), Vector3.Dot(v1, v2)) * 57.29578f;
	}

	// Token: 0x060034DD RID: 13533 RVA: 0x00172804 File Offset: 0x00170A04
	public static Transform SearchHierarchyForBone(this Transform current, string name)
	{
		if (current.name == name)
		{
			return current;
		}
		for (int i = 0; i < current.childCount; i++)
		{
			Transform transform = current.GetChild(i).SearchHierarchyForBone(name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x060034DE RID: 13534 RVA: 0x0017284C File Offset: 0x00170A4C
	public static void SetLayerRecursively(this GameObject gameObject, int layer)
	{
		gameObject.layer = layer;
		foreach (object obj in gameObject.transform)
		{
			((Transform)obj).gameObject.SetLayerRecursively(layer);
		}
	}

	// Token: 0x060034DF RID: 13535 RVA: 0x001728B0 File Offset: 0x00170AB0
	public static void SwitchLayerRecursively(this GameObject gameObject, int fromlayer, int tolayer)
	{
		if (gameObject.layer == fromlayer)
		{
			gameObject.layer = tolayer;
		}
		foreach (object obj in gameObject.transform)
		{
			((Transform)obj).gameObject.SwitchLayerRecursively(fromlayer, tolayer);
		}
	}

	// Token: 0x060034E0 RID: 13536 RVA: 0x00172920 File Offset: 0x00170B20
	public static string TokenGenerator()
	{
		System.Random random = new System.Random(DateTime.Now.Millisecond);
		int num = 20;
		string text = "";
		for (int i = 1; i <= num; i++)
		{
			text += ((char)(65 + random.Next(0, 26))).ToString();
		}
		return text;
	}

	// Token: 0x060034E1 RID: 13537 RVA: 0x00172977 File Offset: 0x00170B77
	public static string Base64Encode(string plainText)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
	}

	// Token: 0x060034E2 RID: 13538 RVA: 0x0017298C File Offset: 0x00170B8C
	public static string Base64Decode(string base64EncodedData)
	{
		byte[] bytes = Convert.FromBase64String(base64EncodedData);
		return Encoding.UTF8.GetString(bytes);
	}

	// Token: 0x060034E3 RID: 13539 RVA: 0x001729AB File Offset: 0x00170BAB
	public static string Reverse(string s)
	{
		char[] array = s.ToCharArray();
		Array.Reverse<char>(array);
		return new string(array);
	}

	// Token: 0x060034E4 RID: 13540 RVA: 0x001729C0 File Offset: 0x00170BC0
	public static ComparisonType GetComparison(string str)
	{
		if (str == "=")
		{
			return ComparisonType.Equal;
		}
		if (str == ">=")
		{
			return ComparisonType.GreaterThanOrEqual;
		}
		if (str == "<=")
		{
			return ComparisonType.LessThanOrEqual;
		}
		if (str == ">")
		{
			return ComparisonType.GreaterThan;
		}
		if (!(str == "<"))
		{
			Debug.LogError("Invalid comparison type: " + str);
			return ComparisonType.Equal;
		}
		return ComparisonType.LessThan;
	}

	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x060034E5 RID: 13541 RVA: 0x00172A2B File Offset: 0x00170C2B
	// (set) Token: 0x060034E6 RID: 13542 RVA: 0x00172A32 File Offset: 0x00170C32
	public static string Clipboard
	{
		get
		{
			return UniPasteBoard.GetClipBoardString();
		}
		set
		{
			UniPasteBoard.SetClipBoardString(value);
		}
	}

	// Token: 0x060034E7 RID: 13543 RVA: 0x00172A3A File Offset: 0x00170C3A
	public static Color SetAlpha(this Color color, float val)
	{
		color.a = val;
		return color;
	}

	// Token: 0x060034E8 RID: 13544 RVA: 0x00172A48 File Offset: 0x00170C48
	public static void SafeDestroy(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		foreach (ParticleSystem particleSystem in go.GetComponentsInChildren<ParticleSystem>(true))
		{
			if (!(particleSystem == null))
			{
				try
				{
					particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
				}
				catch (MissingReferenceException)
				{
				}
			}
		}
		UnityEngine.Object.Destroy(go);
	}
}
