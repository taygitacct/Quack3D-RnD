using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200086F RID: 2159
	[CutsceneItem("Game Object", "Send Message", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SendMessageGameObject : CinemaActorEvent
	{
		// Token: 0x06003ACF RID: 15055 RVA: 0x00191678 File Offset: 0x0018F878
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				switch (this.ParameterType)
				{
				case SendMessageGameObject.SendMessageValueType.Int:
					this.Parameter = this.intValue;
					break;
				case SendMessageGameObject.SendMessageValueType.Float:
					this.Parameter = this.floatValue;
					break;
				case SendMessageGameObject.SendMessageValueType.Double:
					this.Parameter = this.doubleValue;
					break;
				case SendMessageGameObject.SendMessageValueType.Bool:
					this.Parameter = this.boolValue;
					break;
				case SendMessageGameObject.SendMessageValueType.String:
					this.Parameter = this.stringValue;
					break;
				default:
					this.Parameter = null;
					break;
				}
				actor.SendMessage(this.MethodName, this.Parameter, this.SendMessageOptions);
			}
		}

		// Token: 0x040039D7 RID: 14807
		public string MethodName = string.Empty;

		// Token: 0x040039D8 RID: 14808
		public object Parameter;

		// Token: 0x040039D9 RID: 14809
		public SendMessageGameObject.SendMessageValueType ParameterType = SendMessageGameObject.SendMessageValueType.Int;

		// Token: 0x040039DA RID: 14810
		public SendMessageOptions SendMessageOptions = SendMessageOptions.DontRequireReceiver;

		// Token: 0x040039DB RID: 14811
		public int intValue;

		// Token: 0x040039DC RID: 14812
		public float floatValue;

		// Token: 0x040039DD RID: 14813
		public double doubleValue;

		// Token: 0x040039DE RID: 14814
		public bool boolValue;

		// Token: 0x040039DF RID: 14815
		public string stringValue = string.Empty;

		// Token: 0x02000E56 RID: 3670
		public enum SendMessageValueType
		{
			// Token: 0x04005480 RID: 21632
			None,
			// Token: 0x04005481 RID: 21633
			Int,
			// Token: 0x04005482 RID: 21634
			Float,
			// Token: 0x04005483 RID: 21635
			Double,
			// Token: 0x04005484 RID: 21636
			Bool,
			// Token: 0x04005485 RID: 21637
			String
		}
	}
}
