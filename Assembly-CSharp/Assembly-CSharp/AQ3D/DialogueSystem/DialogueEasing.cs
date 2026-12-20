using System;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000819 RID: 2073
	public static class DialogueEasing
	{
		// Token: 0x06003936 RID: 14646 RVA: 0x001885F8 File Offset: 0x001867F8
		public static float Evaluate(int easing, float t)
		{
			t = Mathf.Clamp01(t);
			switch (easing)
			{
			case 1:
				return 1f - Mathf.Cos(t * 3.1415927f * 0.5f);
			case 2:
				return Mathf.Sin(t * 3.1415927f * 0.5f);
			case 3:
				return t * t;
			case 4:
				return t * t * (3f - 2f * t);
			case 5:
				return -(Mathf.Cos(3.1415927f * t) - 1f) * 0.5f;
			case 6:
			{
				float num = t - 1f;
				return 1f + 2.70158f * num * num * num + 1.70158f * num * num;
			}
			case 7:
				return DialogueEasing.BounceOut(t);
			case 8:
				if (t <= 0f || t >= 1f)
				{
					return t;
				}
				return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * 2.0943952f) + 1f;
			default:
				return t;
			}
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x00188708 File Offset: 0x00186908
		private static float BounceOut(float t)
		{
			if (t < 0.36363637f)
			{
				return 7.5625f * t * t;
			}
			if (t < 0.72727275f)
			{
				return 7.5625f * (t -= 0.54545456f) * t + 0.75f;
			}
			if (t < 0.90909094f)
			{
				return 7.5625f * (t -= 0.8181818f) * t + 0.9375f;
			}
			return 7.5625f * (t -= 0.95454544f) * t + 0.984375f;
		}

		// Token: 0x04003815 RID: 14357
		public const int Linear = 0;

		// Token: 0x04003816 RID: 14358
		public const int EaseIn = 1;

		// Token: 0x04003817 RID: 14359
		public const int EaseOut = 2;

		// Token: 0x04003818 RID: 14360
		public const int Quadratic = 3;

		// Token: 0x04003819 RID: 14361
		public const int SmoothStep = 4;

		// Token: 0x0400381A RID: 14362
		public const int EaseInOut = 5;

		// Token: 0x0400381B RID: 14363
		public const int Overshoot = 6;

		// Token: 0x0400381C RID: 14364
		public const int Bounce = 7;

		// Token: 0x0400381D RID: 14365
		public const int Elastic = 8;
	}
}
