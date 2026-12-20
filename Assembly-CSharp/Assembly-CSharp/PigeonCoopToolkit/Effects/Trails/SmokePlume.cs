using System;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000830 RID: 2096
	[AddComponentMenu("Pigeon Coop Toolkit/Effects/Smoke Plume")]
	public class SmokePlume : TrailRenderer_Base
	{
		// Token: 0x060039A4 RID: 14756 RVA: 0x0018B675 File Offset: 0x00189875
		protected override void Start()
		{
			base.Start();
			this._timeSincePoint = 0f;
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x0018B688 File Offset: 0x00189888
		protected override void OnStartEmit()
		{
			this._timeSincePoint = 0f;
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x0018B698 File Offset: 0x00189898
		protected override void Reset()
		{
			base.Reset();
			this.TrailData.SizeOverLife = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f),
				new Keyframe(0.5f, 0.2f),
				new Keyframe(1f, 0.2f)
			});
			this.TrailData.Lifetime = 6f;
			this.ConstantForce = Vector3.up * 0.5f;
			this.TimeBetweenPoints = 0.1f;
			this.RandomForceScale = 0.05f;
			this.MaxNumberOfPoints = 50;
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x0018B748 File Offset: 0x00189948
		protected override void Update()
		{
			if (this._emit)
			{
				this._timeSincePoint += (this._noDecay ? 0f : Time.deltaTime);
				if (this._timeSincePoint >= this.TimeBetweenPoints)
				{
					base.AddPoint(new SmokeTrailPoint(), this._t.position);
					this._timeSincePoint = 0f;
				}
			}
			base.Update();
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x0018B7B3 File Offset: 0x001899B3
		protected override void InitialiseNewPoint(PCTrailPoint newPoint)
		{
			((SmokeTrailPoint)newPoint).RandomVec = UnityEngine.Random.onUnitSphere * this.RandomForceScale;
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x0018B7D0 File Offset: 0x001899D0
		protected override void UpdateTrail(PCTrail trail, float deltaTime)
		{
			if (this._noDecay)
			{
				return;
			}
			foreach (PCTrailPoint pctrailPoint in trail.Points)
			{
				pctrailPoint.Position += this.ConstantForce * deltaTime;
			}
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x0018B83C File Offset: 0x00189A3C
		protected override int GetMaxNumberOfPoints()
		{
			return this.MaxNumberOfPoints;
		}

		// Token: 0x040038E7 RID: 14567
		public float TimeBetweenPoints = 0.1f;

		// Token: 0x040038E8 RID: 14568
		public Vector3 ConstantForce = Vector3.up * 0.5f;

		// Token: 0x040038E9 RID: 14569
		public float RandomForceScale = 0.05f;

		// Token: 0x040038EA RID: 14570
		public int MaxNumberOfPoints = 50;

		// Token: 0x040038EB RID: 14571
		private float _timeSincePoint;
	}
}
