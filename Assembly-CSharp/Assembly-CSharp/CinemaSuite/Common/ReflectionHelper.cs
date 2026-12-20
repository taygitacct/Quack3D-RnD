using System;
using System.Reflection;

namespace CinemaSuite.Common
{
	// Token: 0x0200084F RID: 2127
	public static class ReflectionHelper
	{
		// Token: 0x06003A5A RID: 14938 RVA: 0x00190732 File Offset: 0x0018E932
		public static Assembly[] GetAssemblies()
		{
			return AppDomain.CurrentDomain.GetAssemblies();
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x0019073E File Offset: 0x0018E93E
		public static Type[] GetTypes(Assembly assembly)
		{
			return assembly.GetTypes();
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x00190746 File Offset: 0x0018E946
		public static bool IsSubclassOf(Type type, Type c)
		{
			return type.IsSubclassOf(c);
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x0019074F File Offset: 0x0018E94F
		public static MemberInfo[] GetMemberInfo(Type type, string name)
		{
			return type.GetMember(name);
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x00190758 File Offset: 0x0018E958
		public static FieldInfo GetField(Type type, string name)
		{
			return type.GetField(name);
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x00190761 File Offset: 0x0018E961
		public static PropertyInfo GetProperty(Type type, string name)
		{
			return type.GetProperty(name);
		}

		// Token: 0x06003A60 RID: 14944 RVA: 0x0019076A File Offset: 0x0018E96A
		public static T[] GetCustomAttributes<T>(Type type, bool inherited) where T : Attribute
		{
			return (T[])type.GetCustomAttributes(typeof(T), inherited);
		}
	}
}
