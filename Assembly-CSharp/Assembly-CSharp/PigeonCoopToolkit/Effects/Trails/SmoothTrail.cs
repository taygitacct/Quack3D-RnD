using System;
using PigeonCoopToolkit.Utillities;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000833 RID: 2099
	[AddComponentMenu("Pigeon Coop Toolkit/Effects/Smooth Trail")]
	public class SmoothTrail : TrailRenderer_Base
	{
		// Token: 0x060039B6 RID: 14774 RVA: 0x0018B9EC File Offset: 0x00189BEC
		protected override void Start()
		{
			base.Start();
			this._lastPosition = this._t.position;
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x0018BA08 File Offset: 0x00189C08
		protected override void Update()
		{
			if (this._emit)
			{
				this._distanceMoved += Vector3.Distance(this._t.position, this._lastPosition);
				if (!Mathf.Approximately(this._distanceMoved, 0f) && this._distanceMoved >= this.MinControlPointDistance)
				{
					this.AddControlPoint(this._t.position);
					this._distanceMoved = 0f;
				}
				else
				{
					this._controlPoints[this._controlPoints.Count - 1].p = this._t.position;
					if (this.TrailData.UseForwardOverride)
					{
						this._controlPoints[this._controlPoints.Count - 1].forward = (this.TrailData.ForwardOverrideRelative ? this._t.TransformDirection(this.TrailData.ForwardOverride.normalized) : this.TrailData.ForwardOverride.normalized);
					}
				}
				this._lastPosition = this._t.position;
			}
			base.Update();
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x0018BB28 File Offset: 0x00189D28
		protected override void OnStartEmit()
		{
			this._lastPosition = this._t.position;
			this._distanceMoved = 0f;
			this._controlPoints = new CircularBuffer<SmoothTrail.ControlPoint>(this.MaxControlPoints);
			this._controlPoints.Add(new SmoothTrail.ControlPoint
			{
				p = this._lastPosition
			});
			if (this.TrailData.UseForwardOverride)
			{
				this._controlPoints[0].forward = (this.TrailData.ForwardOverrideRelative ? this._t.TransformDirection(this.TrailData.ForwardOverride.normalized) : this.TrailData.ForwardOverride.normalized);
			}
			base.AddPoint(new PCTrailPoint(), this._lastPosition);
			this.AddControlPoint(this._lastPosition);
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x0018BBF4 File Offset: 0x00189DF4
		protected override void UpdateTrail(PCTrail trail, float deltaTime)
		{
			if (!trail.IsActiveTrail)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < this._controlPoints.Count; i++)
			{
				trail.Points[num].Position = this._controlPoints[i].p;
				if (this.TrailData.UseForwardOverride)
				{
					trail.Points[num].Forward = this._controlPoints[i].forward;
				}
				num++;
				if (i < this._controlPoints.Count - 1)
				{
					float d = Vector3.Distance(this._controlPoints[i].p, this._controlPoints[i + 1].p) / 2f;
					Vector3 curveStartHandle;
					if (i == 0)
					{
						curveStartHandle = this._controlPoints[i].p + (this._controlPoints[i + 1].p - this._controlPoints[i].p).normalized * d;
					}
					else
					{
						curveStartHandle = this._controlPoints[i].p + (this._controlPoints[i + 1].p - this._controlPoints[i - 1].p).normalized * d;
					}
					int num2 = i + 1;
					Vector3 curveEndHandle;
					if (num2 == this._controlPoints.Count - 1)
					{
						curveEndHandle = this._controlPoints[num2].p + (this._controlPoints[num2 - 1].p - this._controlPoints[num2].p).normalized * d;
					}
					else
					{
						curveEndHandle = this._controlPoints[num2].p + (this._controlPoints[num2 - 1].p - this._controlPoints[num2 + 1].p).normalized * d;
					}
					PCTrailPoint pctrailPoint = trail.Points[num - 1];
					PCTrailPoint pctrailPoint2 = trail.Points[num - 1 + this.PointsBetweenControlPoints + 1];
					for (int j = 0; j < this.PointsBetweenControlPoints; j++)
					{
						float t = ((float)j + 1f) / ((float)this.PointsBetweenControlPoints + 1f);
						trail.Points[num].Position = this.GetPointAlongCurve(this._controlPoints[i].p, curveStartHandle, this._controlPoints[i + 1].p, curveEndHandle, t, 0.3f);
						trail.Points[num].SetTimeActive(Mathf.Lerp(pctrailPoint.TimeActive(), pctrailPoint2.TimeActive(), t));
						if (this.TrailData.UseForwardOverride)
						{
							trail.Points[num].Forward = Vector3.Lerp(pctrailPoint.Forward, pctrailPoint2.Forward, t);
						}
						num++;
					}
				}
			}
			int num3 = this._controlPoints.Count - 1 + (this._controlPoints.Count - 1) * this.PointsBetweenControlPoints;
			int num4 = num3 - this.PointsBetweenControlPoints - 1;
			int num5 = num3 + 1;
			float num6 = trail.Points[num4].GetDistanceFromStart();
			for (int k = num4 + 1; k < num5; k++)
			{
				num6 += Vector3.Distance(trail.Points[k - 1].Position, trail.Points[k].Position);
				trail.Points[k].SetDistanceFromStart(num6);
			}
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x0018BFD4 File Offset: 0x0018A1D4
		protected override void Reset()
		{
			base.Reset();
			this.MinControlPointDistance = 0.1f;
			this.MaxControlPoints = 15;
			this.PointsBetweenControlPoints = 4;
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x0018BFF8 File Offset: 0x0018A1F8
		protected override void OnTranslate(Vector3 t)
		{
			this._lastPosition += t;
			for (int i = 0; i < this._controlPoints.Count; i++)
			{
				this._controlPoints[i].p += t;
			}
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x0018C04C File Offset: 0x0018A24C
		private void AddControlPoint(Vector3 position)
		{
			for (int i = 0; i < this.PointsBetweenControlPoints; i++)
			{
				base.AddPoint(new PCTrailPoint(), position);
			}
			base.AddPoint(new PCTrailPoint(), position);
			SmoothTrail.ControlPoint controlPoint = new SmoothTrail.ControlPoint
			{
				p = position
			};
			if (this.TrailData.UseForwardOverride)
			{
				controlPoint.forward = (this.TrailData.ForwardOverrideRelative ? this._t.TransformDirection(this.TrailData.ForwardOverride.normalized) : this.TrailData.ForwardOverride.normalized);
			}
			this._controlPoints.Add(controlPoint);
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x0018C0E8 File Offset: 0x0018A2E8
		protected override int GetMaxNumberOfPoints()
		{
			return this.MaxControlPoints + this.MaxControlPoints * this.PointsBetweenControlPoints;
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x0018C100 File Offset: 0x0018A300
		public Vector3 GetPointAlongCurve(Vector3 curveStart, Vector3 curveStartHandle, Vector3 curveEnd, Vector3 curveEndHandle, float t, float crease)
		{
			float num = 1f - t;
			float num2 = Mathf.Pow(num, 3f);
			float num3 = Mathf.Pow(num, 2f);
			float num4 = 1f - crease;
			return (num2 * curveStart * num4 + 3f * num3 * t * curveStartHandle * crease + 3f * num * Mathf.Pow(t, 2f) * curveEndHandle * crease + Mathf.Pow(t, 3f) * curveEnd * num4) / (num2 * num4 + 3f * num3 * t * crease + 3f * num * Mathf.Pow(t, 2f) * crease + Mathf.Pow(t, 3f) * num4);
		}

		// Token: 0x040038F2 RID: 14578
		public float MinControlPointDistance = 0.1f;

		// Token: 0x040038F3 RID: 14579
		public int MaxControlPoints = 15;

		// Token: 0x040038F4 RID: 14580
		public int PointsBetweenControlPoints = 4;

		// Token: 0x040038F5 RID: 14581
		private Vector3 _lastPosition;

		// Token: 0x040038F6 RID: 14582
		private float _distanceMoved;

		// Token: 0x040038F7 RID: 14583
		private CircularBuffer<SmoothTrail.ControlPoint> _controlPoints;

		// Token: 0x02000E51 RID: 3665
		private class ControlPoint
		{
			// Token: 0x0400546A RID: 21610
			public Vector3 p;

			// Token: 0x0400546B RID: 21611
			public Vector3 forward;
		}
	}
}
