using System;
using System.Collections.Generic;
using System.Reflection;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B5 RID: 2229
	[Serializable]
	public class MemberClipCurveData
	{
		// Token: 0x06003C77 RID: 15479 RVA: 0x00196424 File Offset: 0x00194624
		public AnimationCurve GetCurve(int i)
		{
			if (i == 1)
			{
				return this.Curve2;
			}
			if (i == 2)
			{
				return this.Curve3;
			}
			if (i == 3)
			{
				return this.Curve4;
			}
			return this.Curve1;
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x0019644D File Offset: 0x0019464D
		public void SetCurve(int i, AnimationCurve newCurve)
		{
			if (i == 1)
			{
				this.Curve2 = newCurve;
				return;
			}
			if (i == 2)
			{
				this.Curve3 = newCurve;
				return;
			}
			if (i == 3)
			{
				this.Curve4 = newCurve;
				return;
			}
			this.Curve1 = newCurve;
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x0019647A File Offset: 0x0019467A
		public void Initialize(GameObject Actor)
		{
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x0019647C File Offset: 0x0019467C
		internal void Reset(GameObject Actor)
		{
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x00196480 File Offset: 0x00194680
		internal object getCurrentValue(Component component)
		{
			if (component == null || this.PropertyName == string.Empty)
			{
				return null;
			}
			Type type = component.GetType();
			object value;
			if (this.IsProperty)
			{
				PropertyInfo property = ReflectionHelper.GetProperty(type, this.PropertyName);
				if (property == null)
				{
					MemberClipCurveData.WarnMissingMember(type, this.PropertyName);
					return null;
				}
				value = property.GetValue(component, null);
			}
			else
			{
				FieldInfo field = ReflectionHelper.GetField(type, this.PropertyName);
				if (field == null)
				{
					MemberClipCurveData.WarnMissingMember(type, this.PropertyName);
					return null;
				}
				value = field.GetValue(component);
			}
			return value;
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x00196518 File Offset: 0x00194718
		internal static void WarnMissingMember(Type type, string memberName)
		{
			string text = type.FullName + "." + memberName;
			if (MemberClipCurveData.warnedMembers.Add(text))
			{
				Debug.LogWarning("[Cinematic] Curve clip member not found (stripped or renamed?): " + text + " - curve skipped.");
			}
		}

		// Token: 0x04003ABB RID: 15035
		public string Type;

		// Token: 0x04003ABC RID: 15036
		public string PropertyName;

		// Token: 0x04003ABD RID: 15037
		public bool IsProperty = true;

		// Token: 0x04003ABE RID: 15038
		public PropertyTypeInfo PropertyType = PropertyTypeInfo.None;

		// Token: 0x04003ABF RID: 15039
		public AnimationCurve Curve1 = new AnimationCurve();

		// Token: 0x04003AC0 RID: 15040
		public AnimationCurve Curve2 = new AnimationCurve();

		// Token: 0x04003AC1 RID: 15041
		public AnimationCurve Curve3 = new AnimationCurve();

		// Token: 0x04003AC2 RID: 15042
		public AnimationCurve Curve4 = new AnimationCurve();

		// Token: 0x04003AC3 RID: 15043
		private static readonly HashSet<string> warnedMembers = new HashSet<string>();
	}
}
