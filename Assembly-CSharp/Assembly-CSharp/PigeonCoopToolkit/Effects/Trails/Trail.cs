using System;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000834 RID: 2100
	[AddComponentMenu("Pigeon Coop Toolkit/Effects/Trail")]
	public class Trail : TrailRenderer_Base
	{
		// Token: 0x060039C0 RID: 14784 RVA: 0x0018C203 File Offset: 0x0018A403
		protected override void Start()
		{
			base.Start();
			this._lastPosition = this._t.position;
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x0018C21C File Offset: 0x0018A41C
		protected override void Update()
		{
			if (this._emit)
			{
				this._distanceMoved += Vector3.Distance(this._t.position, this._lastPosition);
				if (this._distanceMoved != 0f && this._distanceMoved >= this.MinVertexDistance)
				{
					base.AddPoint(new PCTrailPoint(), this._t.position);
					this._distanceMoved = 0f;
				}
				this._lastPosition = this._t.position;
			}
			base.Update();
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x0018C2A7 File Offset: 0x0018A4A7
		protected override void OnStartEmit()
		{
			this._lastPosition = this._t.position;
			this._distanceMoved = 0f;
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x0018C2C5 File Offset: 0x0018A4C5
		protected override void Reset()
		{
			base.Reset();
			this.MinVertexDistance = 0.1f;
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x0018C2D8 File Offset: 0x0018A4D8
		protected override void OnTranslate(Vector3 t)
		{
			this._lastPosition += t;
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x0018C2EC File Offset: 0x0018A4EC
		protected override int GetMaxNumberOfPoints()
		{
			return this.MaxNumberOfPoints;
		}

		// Token: 0x040038F8 RID: 14584
		public float MinVertexDistance = 0.1f;

		// Token: 0x040038F9 RID: 14585
		public int MaxNumberOfPoints = 50;

		// Token: 0x040038FA RID: 14586
		private Vector3 _lastPosition;

		// Token: 0x040038FB RID: 14587
		private float _distanceMoved;
	}
}
