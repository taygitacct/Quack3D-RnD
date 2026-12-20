using System;

namespace StatCurves.LiveEvents
{
	// Token: 0x020007AF RID: 1967
	public class LiveEventClientHandlerRegistry
	{
		// Token: 0x06003817 RID: 14359 RVA: 0x00184CF7 File Offset: 0x00182EF7
		public LiveEventClientHandlerRegistry(int handlerCount)
		{
			this.Handlers = new Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>[handlerCount];
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x00184D0C File Offset: 0x00182F0C
		public void AddHandler(LiveEventSchema schema, Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int> handler, int schemaID)
		{
			int num = schema.CommandSchemaIndices[schemaID];
			this.Handlers[num] = handler;
		}

		// Token: 0x04003657 RID: 13911
		public Action<LiveEvent, LiveEventSchema, LiveEventClientPlayer, int>[] Handlers;
	}
}
