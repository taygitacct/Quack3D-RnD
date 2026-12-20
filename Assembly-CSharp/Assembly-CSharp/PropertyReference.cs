using System;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

// Token: 0x02000204 RID: 516
[Serializable]
public class PropertyReference
{
	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0003F7F0 File Offset: 0x0003D9F0
	// (set) Token: 0x06000B13 RID: 2835 RVA: 0x0003F7F8 File Offset: 0x0003D9F8
	public Component target
	{
		get
		{
			return this.mTarget;
		}
		set
		{
			this.mTarget = value;
			this.mProperty = null;
			this.mField = null;
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0003F80F File Offset: 0x0003DA0F
	// (set) Token: 0x06000B15 RID: 2837 RVA: 0x0003F817 File Offset: 0x0003DA17
	public string name
	{
		get
		{
			return this.mName;
		}
		set
		{
			this.mName = value;
			this.mProperty = null;
			this.mField = null;
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000B16 RID: 2838 RVA: 0x0003F82E File Offset: 0x0003DA2E
	public bool isValid
	{
		get
		{
			return this.mTarget != null && !string.IsNullOrEmpty(this.mName);
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0003F850 File Offset: 0x0003DA50
	public bool isEnabled
	{
		get
		{
			if (this.mTarget == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = this.mTarget as MonoBehaviour;
			return monoBehaviour == null || monoBehaviour.enabled;
		}
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x0003F88A File Offset: 0x0003DA8A
	public PropertyReference()
	{
	}

	// Token: 0x06000B19 RID: 2841 RVA: 0x0003F892 File Offset: 0x0003DA92
	public PropertyReference(Component target, string fieldName)
	{
		this.mTarget = target;
		this.mName = fieldName;
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x0003F8A8 File Offset: 0x0003DAA8
	public Type GetPropertyType()
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty != null)
		{
			return this.mProperty.PropertyType;
		}
		if (this.mField != null)
		{
			return this.mField.FieldType;
		}
		return typeof(void);
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0003F920 File Offset: 0x0003DB20
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return !this.isValid;
		}
		if (obj is PropertyReference)
		{
			PropertyReference propertyReference = obj as PropertyReference;
			return this.mTarget == propertyReference.mTarget && string.Equals(this.mName, propertyReference.mName);
		}
		return false;
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x0003F971 File Offset: 0x0003DB71
	public override int GetHashCode()
	{
		return PropertyReference.s_Hash;
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x0003F978 File Offset: 0x0003DB78
	public void Set(Component target, string methodName)
	{
		this.mTarget = target;
		this.mName = methodName;
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x0003F988 File Offset: 0x0003DB88
	public void Clear()
	{
		this.mTarget = null;
		this.mName = null;
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x0003F998 File Offset: 0x0003DB98
	public void Reset()
	{
		this.mField = null;
		this.mProperty = null;
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x0003F9A8 File Offset: 0x0003DBA8
	public override string ToString()
	{
		return PropertyReference.ToString(this.mTarget, this.name);
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x0003F9BC File Offset: 0x0003DBBC
	public static string ToString(Component comp, string property)
	{
		if (!(comp != null))
		{
			return null;
		}
		string text = comp.GetType().ToString();
		int num = text.LastIndexOf('.');
		if (num > 0)
		{
			text = text.Substring(num + 1);
		}
		if (!string.IsNullOrEmpty(property))
		{
			return text + "." + property;
		}
		return text + ".[property]";
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x0003FA18 File Offset: 0x0003DC18
	[DebuggerHidden]
	[DebuggerStepThrough]
	public object Get()
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty != null)
		{
			if (this.mProperty.CanRead)
			{
				return this.mProperty.GetValue(this.mTarget, null);
			}
		}
		else if (this.mField != null)
		{
			return this.mField.GetValue(this.mTarget);
		}
		return null;
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x0003FAA0 File Offset: 0x0003DCA0
	[DebuggerHidden]
	[DebuggerStepThrough]
	public bool Set(object value)
	{
		if (this.mProperty == null && this.mField == null && this.isValid)
		{
			this.Cache();
		}
		if (this.mProperty == null && this.mField == null)
		{
			return false;
		}
		if (value == null)
		{
			try
			{
				if (!(this.mProperty != null))
				{
					this.mField.SetValue(this.mTarget, null);
					return true;
				}
				if (this.mProperty.CanWrite)
				{
					this.mProperty.SetValue(this.mTarget, null, null);
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}
		if (!this.Convert(ref value))
		{
			if (Application.isPlaying)
			{
				string str = "Unable to convert ";
				Type type = value.GetType();
				string str2 = (type != null) ? type.ToString() : null;
				string str3 = " to ";
				Type propertyType = this.GetPropertyType();
				UnityEngine.Debug.LogError(str + str2 + str3 + ((propertyType != null) ? propertyType.ToString() : null));
			}
		}
		else
		{
			if (this.mField != null)
			{
				this.mField.SetValue(this.mTarget, value);
				return true;
			}
			if (this.mProperty.CanWrite)
			{
				this.mProperty.SetValue(this.mTarget, value, null);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0003FBF4 File Offset: 0x0003DDF4
	[DebuggerHidden]
	[DebuggerStepThrough]
	private bool Cache()
	{
		if (this.mTarget != null && !string.IsNullOrEmpty(this.mName))
		{
			Type type = this.mTarget.GetType();
			this.mField = type.GetField(this.mName);
			this.mProperty = type.GetProperty(this.mName);
		}
		else
		{
			this.mField = null;
			this.mProperty = null;
		}
		return this.mField != null || this.mProperty != null;
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0003FC78 File Offset: 0x0003DE78
	private bool Convert(ref object value)
	{
		if (this.mTarget == null)
		{
			return false;
		}
		Type propertyType = this.GetPropertyType();
		Type from;
		if (value == null)
		{
			if (!propertyType.IsClass)
			{
				return false;
			}
			from = propertyType;
		}
		else
		{
			from = value.GetType();
		}
		return PropertyReference.Convert(ref value, from, propertyType);
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x0003FCC0 File Offset: 0x0003DEC0
	public static bool Convert(Type from, Type to)
	{
		object obj = null;
		return PropertyReference.Convert(ref obj, from, to);
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x0003FCD8 File Offset: 0x0003DED8
	public static bool Convert(object value, Type to)
	{
		if (value == null)
		{
			value = null;
			return PropertyReference.Convert(ref value, to, to);
		}
		return PropertyReference.Convert(ref value, value.GetType(), to);
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x0003FCF8 File Offset: 0x0003DEF8
	public static bool Convert(ref object value, Type from, Type to)
	{
		if (to.IsAssignableFrom(from))
		{
			return true;
		}
		if (to == typeof(string))
		{
			value = ((value != null) ? value.ToString() : "null");
			return true;
		}
		if (value == null)
		{
			return false;
		}
		if (to == typeof(int))
		{
			if (from == typeof(string))
			{
				int num;
				if (int.TryParse((string)value, out num))
				{
					value = num;
					return true;
				}
			}
			else
			{
				if (from == typeof(float))
				{
					value = Mathf.RoundToInt((float)value);
					return true;
				}
				if (from == typeof(double))
				{
					value = (int)Math.Round((double)value);
				}
			}
		}
		else if (to == typeof(float))
		{
			if (from == typeof(string))
			{
				float num2;
				if (float.TryParse((string)value, out num2))
				{
					value = num2;
					return true;
				}
			}
			else if (from == typeof(double))
			{
				value = (float)((double)value);
			}
			else if (from == typeof(int))
			{
				value = (float)((int)value);
			}
		}
		else if (to == typeof(double))
		{
			if (from == typeof(string))
			{
				double num3;
				if (double.TryParse((string)value, out num3))
				{
					value = num3;
					return true;
				}
			}
			else if (from == typeof(float))
			{
				value = (double)((float)value);
			}
			else if (from == typeof(int))
			{
				value = (double)((int)value);
			}
		}
		return false;
	}

	// Token: 0x040008C1 RID: 2241
	[SerializeField]
	private Component mTarget;

	// Token: 0x040008C2 RID: 2242
	[SerializeField]
	private string mName;

	// Token: 0x040008C3 RID: 2243
	private FieldInfo mField;

	// Token: 0x040008C4 RID: 2244
	private PropertyInfo mProperty;

	// Token: 0x040008C5 RID: 2245
	private static int s_Hash = "PropertyBinding".GetHashCode();
}
