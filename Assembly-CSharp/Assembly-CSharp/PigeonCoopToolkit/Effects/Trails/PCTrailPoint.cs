using System;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000837 RID: 2103
	public class PCTrailPoint
	{
		// Token: 0x060039E5 RID: 14821 RVA: 0x0018D481 File Offset: 0x0018B681
		public virtual void Update(float deltaTime)
		{
			this._timeActive += deltaTime;
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x0018D491 File Offset: 0x0018B691
		public float TimeActive()
		{
			return this._timeActive;
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x0018D499 File Offset: 0x0018B699
		public void SetTimeActive(float time)
		{
			this._timeActive = time;
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x0018D4A2 File Offset: 0x0018B6A2
		public void SetDistanceFromStart(float distance)
		{
			this._distance = distance;
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x0018D4AB File Offset: 0x0018B6AB
		public float GetDistanceFromStart()
		{
			return this._distance;
		}

		// Token: 0x04003910 RID: 14608
		public Vector3 Forward;

		// Token: 0x04003911 RID: 14609
		public Vector3 Position;

		// Token: 0x04003912 RID: 14610
		public int PointNumber;

		// Token: 0x04003913 RID: 14611
		private float _timeActive;

		// Token: 0x04003914 RID: 14612
		private float _distance;
	}
}
