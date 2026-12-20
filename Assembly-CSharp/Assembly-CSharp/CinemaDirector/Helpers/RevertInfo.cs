using System;
using System.Linq;
using System.Reflection;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector.Helpers
{
	// Token: 0x020008DF RID: 2271
	public class RevertInfo
	{
		// Token: 0x06003D66 RID: 15718 RVA: 0x001998C3 File Offset: 0x00197AC3
		public RevertInfo(MonoBehaviour monoBehaviour, Type type, string memberName, object value)
		{
			this.MonoBehaviour = monoBehaviour;
			this.Type = type;
			this.value = value;
			this.MemberInfo = ReflectionHelper.GetMemberInfo(type, memberName);
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x001998EE File Offset: 0x00197AEE
		public RevertInfo(MonoBehaviour monoBehaviour, object obj, string memberName, object value)
		{
			this.MonoBehaviour = monoBehaviour;
			this.Instance = obj;
			this.Type = obj.GetType();
			this.value = value;
			this.MemberInfo = ReflectionHelper.GetMemberInfo(this.Type, memberName);
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x0019992C File Offset: 0x00197B2C
		public void Revert()
		{
			if (this.MemberInfo != null && this.MemberInfo.Length != 0)
			{
				if (this.MemberInfo[0] is FieldInfo)
				{
					FieldInfo fieldInfo = this.MemberInfo[0] as FieldInfo;
					if (fieldInfo.IsStatic || (!fieldInfo.IsStatic && this.Instance != null))
					{
						fieldInfo.SetValue(this.Instance, this.value);
						return;
					}
				}
				else
				{
					if (this.MemberInfo[0] is PropertyInfo)
					{
						(this.MemberInfo[0] as PropertyInfo).SetValue(this.Instance, this.value, null);
						return;
					}
					if (this.MemberInfo[0] is MethodInfo)
					{
						Type[] array = new Type[0];
						if (this.value.GetType().IsArray)
						{
							object[] array2 = (object[])this.value;
							array = new Type[array2.Length];
							for (int i = 0; i < array2.Length; i++)
							{
								array[i] = array2[i].GetType();
							}
						}
						else if (this.value != null)
						{
							array = new Type[]
							{
								this.value.GetType()
							};
						}
						int num = -1;
						for (int j = 0; j < this.MemberInfo.Length; j++)
						{
							ParameterInfo[] parameters = (this.MemberInfo[j] as MethodInfo).GetParameters();
							Type[] array3 = new Type[parameters.Length];
							for (int k = 0; k < parameters.Length; k++)
							{
								array3[k] = parameters[k].ParameterType;
							}
							if (array.SequenceEqual(array3))
							{
								num = j;
								break;
							}
						}
						if (num != -1)
						{
							MethodInfo methodInfo = this.MemberInfo[num] as MethodInfo;
							if (methodInfo.IsStatic || (!methodInfo.IsStatic && this.Instance != null))
							{
								if (this.value == null)
								{
									methodInfo.Invoke(this.Instance, null);
									return;
								}
								if (this.value.GetType().IsArray)
								{
									methodInfo.Invoke(this.Instance, (object[])this.value);
									return;
								}
								methodInfo.Invoke(this.Instance, new object[]
								{
									this.value
								});
								return;
							}
						}
						else
						{
							string[] array4 = new string[5];
							array4[0] = "Error while reverting: Could not find method \"";
							array4[1] = this.MemberInfo[0].Name;
							array4[2] = "\" that accepts parameters {";
							array4[3] = string.Join(", ", (from v in array
							select v.ToString()).ToArray<string>());
							array4[4] = "}.";
							Debug.LogError(string.Concat(array4));
						}
					}
				}
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06003D69 RID: 15721 RVA: 0x00199BBC File Offset: 0x00197DBC
		public RevertMode RuntimeRevert
		{
			get
			{
				return (this.MonoBehaviour as IRevertable).RuntimeRevertMode;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06003D6A RID: 15722 RVA: 0x00199BCE File Offset: 0x00197DCE
		public RevertMode EditorRevert
		{
			get
			{
				return (this.MonoBehaviour as IRevertable).EditorRevertMode;
			}
		}

		// Token: 0x04003B0A RID: 15114
		private MonoBehaviour MonoBehaviour;

		// Token: 0x04003B0B RID: 15115
		private Type Type;

		// Token: 0x04003B0C RID: 15116
		private object Instance;

		// Token: 0x04003B0D RID: 15117
		private MemberInfo[] MemberInfo;

		// Token: 0x04003B0E RID: 15118
		private object value;
	}
}
