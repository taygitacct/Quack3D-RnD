using System;
using System.Collections.Generic;
using UnityEngine;

namespace StatCurves.LiveEvents
{
	// Token: 0x020007B0 RID: 1968
	public class LiveEventClientPlayer : LiveEventPlayer
	{
		// Token: 0x06003819 RID: 14361 RVA: 0x00184D2F File Offset: 0x00182F2F
		public LiveEventClientPlayer(LiveEvent liveEvent, LiveEventSchema schema, LiveEventClientHandlerRegistry handlerRegistry, DateTime startTime) : base(liveEvent, schema, startTime)
		{
			this.handlerRegistry = handlerRegistry;
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x00184D44 File Offset: 0x00182F44
		public override void Stop()
		{
			base.Stop();
			if (this.playedSfx == null)
			{
				return;
			}
			foreach (string clipname in this.playedSfx)
			{
				AudioManager.Stop(clipname);
			}
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x00184DA4 File Offset: 0x00182FA4
		public void AddSfxClipName(string sfx)
		{
			if (this.playedSfx == null)
			{
				this.playedSfx = new HashSet<string>();
			}
			this.playedSfx.Add(sfx);
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x00184DC8 File Offset: 0x00182FC8
		protected override void PlayCommand(int commandIndex, int schemaIndex)
		{
			try
			{
				Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int> action = this.handlerRegistry.Handlers[schemaIndex];
				if (action != null)
				{
					action(this.liveEvent, this.schema, this, commandIndex);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x04003658 RID: 13912
		private readonly LiveEventClientHandlerRegistry handlerRegistry;

		// Token: 0x04003659 RID: 13913
		private HashSet<string> playedSfx;
	}
}
