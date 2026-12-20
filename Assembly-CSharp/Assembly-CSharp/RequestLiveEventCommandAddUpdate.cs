using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;

// Token: 0x02000395 RID: 917
public class RequestLiveEventCommandAddUpdate : Request
{
	// Token: 0x06001EB7 RID: 7863 RVA: 0x000BD65C File Offset: 0x000BB85C
	public RequestLiveEventCommandAddUpdate(int liveEventID, int commandID, int commandSchemaID, int timeMilliseconds, List<LiveEventDBManager.LiveEventIntField> intFields, List<LiveEventDBManager.LiveEventFloatField> floatFields, List<LiveEventDBManager.LiveEventStringField> stringFields, List<LiveEventDBManager.LiveEventBoolField> boolFields)
	{
		this.type = 54;
		this.cmd = 1;
		this.LiveEventID = liveEventID;
		this.CommandID = commandID;
		this.CommandSchemaID = commandSchemaID;
		this.TimeMilliseconds = timeMilliseconds;
		this.IntFields = intFields;
		this.FloatFields = floatFields;
		this.StringFields = stringFields;
		this.BoolFields = boolFields;
	}

	// Token: 0x040017E9 RID: 6121
	public int LiveEventID;

	// Token: 0x040017EA RID: 6122
	public int CommandID;

	// Token: 0x040017EB RID: 6123
	public int CommandSchemaID;

	// Token: 0x040017EC RID: 6124
	public int TimeMilliseconds;

	// Token: 0x040017ED RID: 6125
	public List<LiveEventDBManager.LiveEventIntField> IntFields;

	// Token: 0x040017EE RID: 6126
	public List<LiveEventDBManager.LiveEventFloatField> FloatFields;

	// Token: 0x040017EF RID: 6127
	public List<LiveEventDBManager.LiveEventStringField> StringFields;

	// Token: 0x040017F0 RID: 6128
	public List<LiveEventDBManager.LiveEventBoolField> BoolFields;
}
