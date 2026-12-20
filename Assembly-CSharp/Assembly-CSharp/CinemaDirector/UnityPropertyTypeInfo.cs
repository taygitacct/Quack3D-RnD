using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008A9 RID: 2217
	public static class UnityPropertyTypeInfo
	{
		// Token: 0x06003C48 RID: 15432 RVA: 0x0019555C File Offset: 0x0019375C
		public static PropertyTypeInfo GetMappedType(Type type)
		{
			if (type == typeof(int))
			{
				return PropertyTypeInfo.Int;
			}
			if (type == typeof(long))
			{
				return PropertyTypeInfo.Long;
			}
			if (type == typeof(float))
			{
				return PropertyTypeInfo.Float;
			}
			if (type == typeof(double))
			{
				return PropertyTypeInfo.Double;
			}
			if (type == typeof(Vector2))
			{
				return PropertyTypeInfo.Vector2;
			}
			if (type == typeof(Vector3))
			{
				return PropertyTypeInfo.Vector3;
			}
			if (type == typeof(Vector4))
			{
				return PropertyTypeInfo.Vector4;
			}
			if (type == typeof(Quaternion))
			{
				return PropertyTypeInfo.Quaternion;
			}
			if (type == typeof(Color))
			{
				return PropertyTypeInfo.Color;
			}
			return PropertyTypeInfo.None;
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x0019561F File Offset: 0x0019381F
		public static int GetCurveCount(int p)
		{
			return UnityPropertyTypeInfo.GetCurveCount((PropertyTypeInfo)p);
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x00195627 File Offset: 0x00193827
		public static int GetCurveCount(PropertyTypeInfo info)
		{
			if (info == PropertyTypeInfo.Int || info == PropertyTypeInfo.Long || info == PropertyTypeInfo.Float || info == PropertyTypeInfo.Double)
			{
				return 1;
			}
			if (info == PropertyTypeInfo.Vector2)
			{
				return 2;
			}
			if (info == PropertyTypeInfo.Vector3)
			{
				return 3;
			}
			if (info == PropertyTypeInfo.Vector4 || info == PropertyTypeInfo.Quaternion || info == PropertyTypeInfo.Color)
			{
				return 4;
			}
			return 0;
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x00195658 File Offset: 0x00193858
		public static Color GetCurveColor(int i)
		{
			Color result = Color.white;
			if (i == 0)
			{
				result = Color.red;
			}
			else if (i == 1)
			{
				result = Color.green;
			}
			else if (i == 2)
			{
				result = Color.blue;
			}
			else if (i == 3)
			{
				result = Color.yellow;
			}
			return result;
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x0019569C File Offset: 0x0019389C
		public static Color GetCurveColor(string Type, string PropertyName, string label, int i)
		{
			Color result = Color.white;
			if (Type == "Transform")
			{
				if (PropertyName == "localPosition" || PropertyName == "position")
				{
					if (label == "x" || i == 0)
					{
						result = Color.red;
					}
					if (label == "y" || i == 1)
					{
						result = Color.green;
					}
					if (label == "z" || i == 2)
					{
						result = Color.blue;
					}
				}
				if (PropertyName == "localEulerAngles")
				{
					if (label == "x" || i == 0)
					{
						result = Color.magenta;
					}
					if (label == "y" || i == 1)
					{
						result = Color.yellow;
					}
					if (label == "z" || i == 2)
					{
						result = Color.cyan;
					}
				}
				if (PropertyName == "localScale")
				{
					if (label == "x" || i == 0)
					{
						result = new Color(0.6745f, 0.4392f, 0.4588f, 1f);
					}
					if (label == "y" || i == 1)
					{
						result = new Color(0.447f, 0.6196f, 0.4588f, 1f);
					}
					if (label == "z" || i == 2)
					{
						result = new Color(0.447f, 0.4392f, 0.7294f, 1f);
					}
				}
			}
			else
			{
				result = UnityPropertyTypeInfo.GetCurveColor(i);
			}
			return result;
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x0019580C File Offset: 0x00193A0C
		public static string GetCurveName(PropertyTypeInfo info, int i)
		{
			string result = "x";
			if (i == 1)
			{
				result = "y";
			}
			else if (i == 2)
			{
				result = "z";
			}
			else if (i == 3)
			{
				result = "w";
			}
			if (info == PropertyTypeInfo.Int || info == PropertyTypeInfo.Long || info == PropertyTypeInfo.Float || info == PropertyTypeInfo.Double)
			{
				result = "value";
			}
			else if (info == PropertyTypeInfo.Color)
			{
				if (i == 0)
				{
					result = "r";
				}
				else if (i == 1)
				{
					result = "g";
				}
				else if (i == 2)
				{
					result = "b";
				}
				else if (i == 3)
				{
					result = "a";
				}
			}
			return result;
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x0019588C File Offset: 0x00193A8C
		public static Type GetUnityType(string typeName)
		{
			if (typeName == "Transform")
			{
				return typeof(Transform);
			}
			if (typeName == "Camera")
			{
				return typeof(Camera);
			}
			if (typeName == "Light")
			{
				return typeof(Light);
			}
			return typeof(Transform);
		}
	}
}
