using System;
using System.Collections.Generic;
using System.Reflection;
using CinemaDirector.Helpers;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008BE RID: 2238
	[CutsceneItem("Curve Clip", "MultiActor Curve Clip", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.MultiActorCurveClipItem
	})]
	[Serializable]
	public class CinemaMultiActorCurveClip : CinemaClipCurve, IRevertable
	{
		// Token: 0x06003CC6 RID: 15558 RVA: 0x00197005 File Offset: 0x00195205
		public CinemaMultiActorCurveClip()
		{
			base.CurveData.Add(new MemberClipCurveData());
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x00197034 File Offset: 0x00195234
		public void SampleTime(float time)
		{
			if (base.Firetime <= time && time <= base.Firetime + base.Duration)
			{
				MemberClipCurveData memberClipCurveData = base.CurveData[0];
				if (memberClipCurveData == null)
				{
					return;
				}
				if (memberClipCurveData.PropertyType == PropertyTypeInfo.None)
				{
					return;
				}
				for (int i = 0; i < this.Components.Count; i++)
				{
					object value = null;
					switch (memberClipCurveData.PropertyType)
					{
					case PropertyTypeInfo.Color:
					{
						Color color;
						color.r = memberClipCurveData.Curve1.Evaluate(time);
						color.g = memberClipCurveData.Curve2.Evaluate(time);
						color.b = memberClipCurveData.Curve3.Evaluate(time);
						color.a = memberClipCurveData.Curve4.Evaluate(time);
						value = color;
						break;
					}
					case PropertyTypeInfo.Double:
					case PropertyTypeInfo.Float:
					case PropertyTypeInfo.Long:
						value = memberClipCurveData.Curve1.Evaluate(time);
						break;
					case PropertyTypeInfo.Int:
						value = Mathf.RoundToInt(memberClipCurveData.Curve1.Evaluate(time));
						break;
					case PropertyTypeInfo.Quaternion:
					{
						Quaternion quaternion;
						quaternion.x = memberClipCurveData.Curve1.Evaluate(time);
						quaternion.y = memberClipCurveData.Curve2.Evaluate(time);
						quaternion.z = memberClipCurveData.Curve3.Evaluate(time);
						quaternion.w = memberClipCurveData.Curve4.Evaluate(time);
						value = quaternion;
						break;
					}
					case PropertyTypeInfo.Vector2:
					{
						Vector2 vector;
						vector.x = memberClipCurveData.Curve1.Evaluate(time);
						vector.y = memberClipCurveData.Curve2.Evaluate(time);
						value = vector;
						break;
					}
					case PropertyTypeInfo.Vector3:
					{
						Vector3 vector2;
						vector2.x = memberClipCurveData.Curve1.Evaluate(time);
						vector2.y = memberClipCurveData.Curve2.Evaluate(time);
						vector2.z = memberClipCurveData.Curve3.Evaluate(time);
						value = vector2;
						break;
					}
					case PropertyTypeInfo.Vector4:
					{
						Vector4 vector3;
						vector3.x = memberClipCurveData.Curve1.Evaluate(time);
						vector3.y = memberClipCurveData.Curve2.Evaluate(time);
						vector3.z = memberClipCurveData.Curve3.Evaluate(time);
						vector3.w = memberClipCurveData.Curve4.Evaluate(time);
						value = vector3;
						break;
					}
					}
					if (this.Components[i] != null && this.Properties[i] != null && this.Properties[i] != "None")
					{
						ReflectionHelper.GetProperty(this.Components[i].GetType(), this.Properties[i]).SetValue(this.Components[i], value, null);
					}
				}
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06003CC8 RID: 15560 RVA: 0x001972F4 File Offset: 0x001954F4
		public List<Transform> Actors
		{
			get
			{
				List<Transform> result = new List<Transform>();
				if (base.transform.parent != null)
				{
					result = (base.transform.parent.GetComponent<MultiCurveTrack>().TrackGroup as MultiActorTrackGroup).Actors;
				}
				return result;
			}
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x0019733C File Offset: 0x0019553C
		public RevertInfo[] CacheState()
		{
			List<RevertInfo> list = new List<RevertInfo>();
			for (int i = 0; i < this.Actors.Count; i++)
			{
				if (i < this.Components.Count && i < this.Properties.Count && this.Components[i] != null && this.Properties[i] != null && this.Properties[i] != "None")
				{
					Component obj = this.Components[i];
					PropertyInfo property = ReflectionHelper.GetProperty(this.Components[i].GetType(), this.Properties[i]);
					list.Add(new RevertInfo(this, obj, this.Properties[i], property.GetValue(this.Components[i], null)));
				}
			}
			return list.ToArray();
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x0019742C File Offset: 0x0019562C
		internal void Revert()
		{
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06003CCB RID: 15563 RVA: 0x0019742E File Offset: 0x0019562E
		// (set) Token: 0x06003CCC RID: 15564 RVA: 0x00197436 File Offset: 0x00195636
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

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06003CCD RID: 15565 RVA: 0x0019743F File Offset: 0x0019563F
		// (set) Token: 0x06003CCE RID: 15566 RVA: 0x00197447 File Offset: 0x00195647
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

		// Token: 0x04003ACB RID: 15051
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003ACC RID: 15052
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003ACD RID: 15053
		public List<Component> Components = new List<Component>();

		// Token: 0x04003ACE RID: 15054
		public List<string> Properties = new List<string>();
	}
}
