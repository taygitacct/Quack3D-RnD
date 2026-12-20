using System;
using System.Collections.Generic;
using System.Reflection;
using CinemaDirector.Helpers;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008BA RID: 2234
	[CutsceneItem("Curve Clip", "Actor Curve Clip", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.CurveClipItem
	})]
	[Serializable]
	public class CinemaActorClipCurve : CinemaClipCurve, IRevertable
	{
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x00196758 File Offset: 0x00194958
		public GameObject Actor
		{
			get
			{
				GameObject result = null;
				if (base.transform.parent != null)
				{
					CurveTrack component = base.transform.parent.GetComponent<CurveTrack>();
					if (component != null && component.Actor != null)
					{
						result = component.Actor.gameObject;
					}
				}
				return result;
			}
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x001967B0 File Offset: 0x001949B0
		protected override bool initializeClipCurves(MemberClipCurveData data, Component component)
		{
			object currentValue = this.GetCurrentValue(component, data.PropertyName, data.IsProperty);
			PropertyTypeInfo propertyType = data.PropertyType;
			float firetime = base.Firetime;
			float timeEnd = base.Firetime + base.Duration;
			if (propertyType == PropertyTypeInfo.Int || propertyType == PropertyTypeInfo.Long || propertyType == PropertyTypeInfo.Float || propertyType == PropertyTypeInfo.Double)
			{
				float num;
				float.TryParse(currentValue.ToString(), out num);
				if (float.IsInfinity(num) || float.IsNaN(num))
				{
					return false;
				}
				data.Curve1 = AnimationCurve.Linear(firetime, num, timeEnd, num);
			}
			else if (propertyType == PropertyTypeInfo.Vector2)
			{
				Vector2 vector = (Vector2)currentValue;
				if (float.IsInfinity(vector.x) || float.IsNaN(vector.x) || float.IsInfinity(vector.y) || float.IsNaN(vector.y))
				{
					return false;
				}
				data.Curve1 = AnimationCurve.Linear(firetime, vector.x, timeEnd, vector.x);
				data.Curve2 = AnimationCurve.Linear(firetime, vector.y, timeEnd, vector.y);
			}
			else if (propertyType == PropertyTypeInfo.Vector3)
			{
				Vector3 vector2 = (Vector3)currentValue;
				if (float.IsInfinity(vector2.x) || float.IsNaN(vector2.x) || float.IsInfinity(vector2.y) || float.IsNaN(vector2.y) || float.IsInfinity(vector2.z) || float.IsNaN(vector2.z))
				{
					return false;
				}
				data.Curve1 = AnimationCurve.Linear(firetime, vector2.x, timeEnd, vector2.x);
				data.Curve2 = AnimationCurve.Linear(firetime, vector2.y, timeEnd, vector2.y);
				data.Curve3 = AnimationCurve.Linear(firetime, vector2.z, timeEnd, vector2.z);
			}
			else if (propertyType == PropertyTypeInfo.Vector4)
			{
				Vector4 vector3 = (Vector4)currentValue;
				if (float.IsInfinity(vector3.x) || float.IsNaN(vector3.x) || float.IsInfinity(vector3.y) || float.IsNaN(vector3.y) || float.IsInfinity(vector3.z) || float.IsNaN(vector3.z) || float.IsInfinity(vector3.w) || float.IsNaN(vector3.w))
				{
					return false;
				}
				data.Curve1 = AnimationCurve.Linear(firetime, vector3.x, timeEnd, vector3.x);
				data.Curve2 = AnimationCurve.Linear(firetime, vector3.y, timeEnd, vector3.y);
				data.Curve3 = AnimationCurve.Linear(firetime, vector3.z, timeEnd, vector3.z);
				data.Curve4 = AnimationCurve.Linear(firetime, vector3.w, timeEnd, vector3.w);
			}
			else if (propertyType == PropertyTypeInfo.Quaternion)
			{
				Quaternion quaternion = (Quaternion)currentValue;
				if (float.IsInfinity(quaternion.x) || float.IsNaN(quaternion.x) || float.IsInfinity(quaternion.y) || float.IsNaN(quaternion.y) || float.IsInfinity(quaternion.z) || float.IsNaN(quaternion.z) || float.IsInfinity(quaternion.w) || float.IsNaN(quaternion.w))
				{
					return false;
				}
				data.Curve1 = AnimationCurve.Linear(firetime, quaternion.x, timeEnd, quaternion.x);
				data.Curve2 = AnimationCurve.Linear(firetime, quaternion.y, timeEnd, quaternion.y);
				data.Curve3 = AnimationCurve.Linear(firetime, quaternion.z, timeEnd, quaternion.z);
				data.Curve4 = AnimationCurve.Linear(firetime, quaternion.w, timeEnd, quaternion.w);
			}
			else if (propertyType == PropertyTypeInfo.Color)
			{
				Color color = (Color)currentValue;
				if (float.IsInfinity(color.r) || float.IsNaN(color.r) || float.IsInfinity(color.g) || float.IsNaN(color.g) || float.IsInfinity(color.b) || float.IsNaN(color.b) || float.IsInfinity(color.a) || float.IsNaN(color.a))
				{
					return false;
				}
				data.Curve1 = AnimationCurve.Linear(firetime, color.r, timeEnd, color.r);
				data.Curve2 = AnimationCurve.Linear(firetime, color.g, timeEnd, color.g);
				data.Curve3 = AnimationCurve.Linear(firetime, color.b, timeEnd, color.b);
				data.Curve4 = AnimationCurve.Linear(firetime, color.a, timeEnd, color.a);
			}
			return true;
		}

		// Token: 0x06003CA5 RID: 15525 RVA: 0x00196C44 File Offset: 0x00194E44
		public object GetCurrentValue(Component component, string propertyName, bool isProperty)
		{
			if (component == null || propertyName == string.Empty)
			{
				return null;
			}
			Type type = component.GetType();
			object value;
			if (isProperty)
			{
				value = ReflectionHelper.GetProperty(type, propertyName).GetValue(component, null);
			}
			else
			{
				value = ReflectionHelper.GetField(type, propertyName).GetValue(component);
			}
			return value;
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x00196C98 File Offset: 0x00194E98
		public override void Initialize()
		{
			for (int i = 0; i < base.CurveData.Count; i++)
			{
				base.CurveData[i].Initialize(this.Actor);
			}
		}

		// Token: 0x06003CA7 RID: 15527 RVA: 0x00196CD4 File Offset: 0x00194ED4
		public RevertInfo[] CacheState()
		{
			List<RevertInfo> list = new List<RevertInfo>();
			if (this.Actor != null)
			{
				for (int i = 0; i < base.CurveData.Count; i++)
				{
					Component component = this.Actor.GetComponent(base.CurveData[i].Type);
					if (component != null)
					{
						RevertInfo item = new RevertInfo(this, component, base.CurveData[i].PropertyName, base.CurveData[i].getCurrentValue(component));
						list.Add(item);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x00196D6C File Offset: 0x00194F6C
		public void SampleTime(float time)
		{
			if (this.Actor == null)
			{
				return;
			}
			if (base.Firetime <= time && time <= base.Firetime + base.Duration)
			{
				for (int i = 0; i < base.CurveData.Count; i++)
				{
					if (!(base.CurveData[i].Type == string.Empty) && !(base.CurveData[i].PropertyName == string.Empty))
					{
						Component component = this.Actor.GetComponent(base.CurveData[i].Type);
						if (component == null)
						{
							return;
						}
						Type type = component.GetType();
						object obj = base.evaluate(base.CurveData[i], time);
						if (base.CurveData[i].IsProperty)
						{
							PropertyInfo property = ReflectionHelper.GetProperty(type, base.CurveData[i].PropertyName);
							if (property == null)
							{
								MemberClipCurveData.WarnMissingMember(type, base.CurveData[i].PropertyName);
							}
							else
							{
								property.SetValue(component, obj, null);
							}
						}
						else
						{
							FieldInfo field = ReflectionHelper.GetField(type, base.CurveData[i].PropertyName);
							if (field == null)
							{
								MemberClipCurveData.WarnMissingMember(type, base.CurveData[i].PropertyName);
							}
							else
							{
								try
								{
									field.SetValue(component, obj);
								}
								catch (ArgumentException)
								{
									field.SetValue(component, Mathf.RoundToInt((float)obj));
								}
							}
						}
					}
				}
				for (int j = 0; j < base.CurveData.Count; j++)
				{
					if (base.CurveData[j].PropertyName == "localEulerAngles")
					{
						this.Actor.transform.hasChanged = false;
					}
				}
			}
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x00196F5C File Offset: 0x0019515C
		internal void Reset()
		{
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06003CAA RID: 15530 RVA: 0x00196F5E File Offset: 0x0019515E
		// (set) Token: 0x06003CAB RID: 15531 RVA: 0x00196F66 File Offset: 0x00195166
		public RevertMode EditorRevertMode
		{
			get
			{
				return this.editorRevertMode;
			}
			set
			{
				this.editorRevertMode = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06003CAC RID: 15532 RVA: 0x00196F6F File Offset: 0x0019516F
		// (set) Token: 0x06003CAD RID: 15533 RVA: 0x00196F77 File Offset: 0x00195177
		public RevertMode RuntimeRevertMode
		{
			get
			{
				return this.runtimeRevertMode;
			}
			set
			{
				this.runtimeRevertMode = value;
			}
		}

		// Token: 0x04003AC9 RID: 15049
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003ACA RID: 15050
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
