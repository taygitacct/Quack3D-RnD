using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007F1 RID: 2033
	public class ResponsePlayAudioClip : Response
	{
		// Token: 0x0400370D RID: 14093
		public string ClipName;

		// Token: 0x0400370E RID: 14094
		public int EntityID;

		// Token: 0x0400370F RID: 14095
		public float Delay;

		// Token: 0x04003710 RID: 14096
		public float Volume;

		// Token: 0x04003711 RID: 14097
		public DateTime TimeStamp;
	}
}
