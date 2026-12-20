using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008B2 RID: 2226
	public abstract class CinemaClipCurve : TimelineAction
	{
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x00196037 File Offset: 0x00194237
		public List<MemberClipCurveData> CurveData
		{
			get
			{
				return this.curveData;
			}
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x0019603F File Offset: 0x0019423F
		protected virtual bool initializeClipCurves(MemberClipCurveData data, Component component)
		{
			return false;
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x00196044 File Offset: 0x00194244
		public void AddClipCurveData(Component component, string name, bool isProperty, Type type)
		{
			MemberClipCurveData memberClipCurveData = new MemberClipCurveData();
			memberClipCurveData.Type = component.GetType().Name;
			memberClipCurveData.PropertyName = name;
			memberClipCurveData.IsProperty = isProperty;
			memberClipCurveData.PropertyType = UnityPropertyTypeInfo.GetMappedType(type);
			if (this.initializeClipCurves(memberClipCurveData, component))
			{
				this.curveData.Add(memberClipCurveData);
				return;
			}
			Debug.LogError("Could not initialize curve clip, invalid initial values.");
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x001960A4 File Offset: 0x001942A4
		protected object evaluate(MemberClipCurveData memberData, float time)
		{
			object result = null;
			switch (memberData.PropertyType)
			{
			case PropertyTypeInfo.Color:
			{
				Color color;
				color.r = memberData.Curve1.Evaluate(time);
				color.g = memberData.Curve2.Evaluate(time);
				color.b = memberData.Curve3.Evaluate(time);
				color.a = memberData.Curve4.Evaluate(time);
				result = color;
				break;
			}
			case PropertyTypeInfo.Double:
			case PropertyTypeInfo.Float:
			case PropertyTypeInfo.Int:
			case PropertyTypeInfo.Long:
				result = memberData.Curve1.Evaluate(time);
				break;
			case PropertyTypeInfo.Quaternion:
			{
				Quaternion quaternion;
				quaternion.x = memberData.Curve1.Evaluate(time);
				quaternion.y = memberData.Curve2.Evaluate(time);
				quaternion.z = memberData.Curve3.Evaluate(time);
				quaternion.w = memberData.Curve4.Evaluate(time);
				result = quaternion;
				break;
			}
			case PropertyTypeInfo.Vector2:
			{
				Vector2 vector;
				vector.x = memberData.Curve1.Evaluate(time);
				vector.y = memberData.Curve2.Evaluate(time);
				result = vector;
				break;
			}
			case PropertyTypeInfo.Vector3:
			{
				Vector3 vector2;
				vector2.x = memberData.Curve1.Evaluate(time);
				vector2.y = memberData.Curve2.Evaluate(time);
				vector2.z = memberData.Curve3.Evaluate(time);
				result = vector2;
				break;
			}
			case PropertyTypeInfo.Vector4:
			{
				Vector4 vector3;
				vector3.x = memberData.Curve1.Evaluate(time);
				vector3.y = memberData.Curve2.Evaluate(time);
				vector3.z = memberData.Curve3.Evaluate(time);
				vector3.w = memberData.Curve4.Evaluate(time);
				result = vector3;
				break;
			}
			}
			return result;
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x00196280 File Offset: 0x00194480
		public void TranslateCurves(float amount)
		{
			base.Firetime += amount;
			for (int i = 0; i < this.curveData.Count; i++)
			{
				int curveCount = UnityPropertyTypeInfo.GetCurveCount(this.curveData[i].PropertyType);
				for (int j = 0; j < curveCount; j++)
				{
					AnimationCurve curve = this.curveData[i].GetCurve(j);
					if (amount > 0f)
					{
						for (int k = curve.length - 1; k >= 0; k--)
						{
							Keyframe keyframe = curve.keys[k];
							Keyframe key = new Keyframe(keyframe.time + amount, keyframe.value, keyframe.inTangent, keyframe.outTangent);
							curve.MoveKey(k, key);
						}
					}
					else
					{
						for (int l = 0; l < curve.length; l++)
						{
							Keyframe keyframe2 = curve.keys[l];
							Keyframe key2 = new Keyframe(keyframe2.time + amount, keyframe2.value, keyframe2.inTangent, keyframe2.outTangent);
							curve.MoveKey(l, key2);
						}
					}
				}
			}
		}

		// Token: 0x04003AB6 RID: 15030
		[SerializeField]
		private List<MemberClipCurveData> curveData = new List<MemberClipCurveData>();
	}
}
