using System;
using StatCurves.LiveEvents;

// Token: 0x020003AE RID: 942
public readonly struct LiveEventCommand
{
	// Token: 0x06001EEC RID: 7916 RVA: 0x000BE3F2 File Offset: 0x000BC5F2
	public LiveEventCommand(LiveEvent liveEvent, LiveEventSchema schema, int commandIndex, int commandSchemaIndex, bool showDefault)
	{
		this.LiveEvent = liveEvent;
		this.Schema = schema;
		this.CommandIndex = commandIndex;
		this.SchemaIndex = commandSchemaIndex;
		this.ShowDefault = showDefault;
	}

	// Token: 0x04001812 RID: 6162
	public readonly LiveEvent LiveEvent;

	// Token: 0x04001813 RID: 6163
	public readonly LiveEventSchema Schema;

	// Token: 0x04001814 RID: 6164
	public readonly int CommandIndex;

	// Token: 0x04001815 RID: 6165
	public readonly int SchemaIndex;

	// Token: 0x04001816 RID: 6166
	public readonly bool ShowDefault;
}
