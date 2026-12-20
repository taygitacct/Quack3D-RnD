using System;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000831 RID: 2097
	[AddComponentMenu("Pigeon Coop Toolkit/Effects/Smoke Trail")]
	public class SmokeTrail : TrailRenderer_Base
	{
		// Token: 0x060039AC RID: 14764 RVA: 0x0018B87F File Offset: 0x00189A7F
		protected override void Start()
		{
			base.Start();
			this._lastPosition = this._t.position;
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x0018B898 File Offset: 0x00189A98
		protected override void Update()
		{
			if (this._emit)
			{
				this._distanceMoved += Vector3.Distance(this._t.position, this._lastPosition);
				if (this._distanceMoved != 0f && this._distanceMoved >= this.MinVertexDistance)
				{
					base.AddPoint(new SmokeTrailPoint(), this._t.position);
					this._distanceMoved = 0f;
				}
				this._lastPosition = this._t.position;
			}
			base.Update();
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x0018B923 File Offset: 0x00189B23
		protected override void OnStartEmit()
		{
			this._lastPosition = this._t.position;
			this._distanceMoved = 0f;
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x0018B941 File Offset: 0x00189B41
		protected override void Reset()
		{
			base.Reset();
			this.MinVertexDistance = 0.1f;
			this.RandomForceScale = 1f;
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x0018B95F File Offset: 0x00189B5F
		protected override void InitialiseNewPoint(PCTrailPoint newPoint)
		{
			((SmokeTrailPoint)newPoint).RandomVec = UnityEngine.Random.onUnitSphere * this.RandomForceScale;
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x0018B97C File Offset: 0x00189B7C
		protected override void OnTranslate(Vector3 t)
		{
			this._lastPosition += t;
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x0018B990 File Offset: 0x00189B90
		protected override int GetMaxNumberOfPoints()
		{
			return this.MaxNumberOfPoints;
		}

		// Token: 0x040038EC RID: 14572
		public float MinVertexDistance = 0.1f;

		// Token: 0x040038ED RID: 14573
		public int MaxNumberOfPoints = 50;

		// Token: 0x040038EE RID: 14574
		private Vector3 _lastPosition;

		// Token: 0x040038EF RID: 14575
		private float _distanceMoved;

		// Token: 0x040038F0 RID: 14576
		public float RandomForceScale = 1f;
	}
}
