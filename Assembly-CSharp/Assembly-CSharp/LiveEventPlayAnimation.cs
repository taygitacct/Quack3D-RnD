using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;

// Token: 0x020003A5 RID: 933
public static class LiveEventPlayAnimation
{
	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x000BDEA6 File Offset: 0x000BC0A6
	public static int SchemaID
	{
		get
		{
			return 13;
		}
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x000BDEAC File Offset: 0x000BC0AC
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventClientPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		string string2 = liveEvent.GetString(schema, commandIndex, 1);
		float @float = liveEvent.GetFloat(schema, commandIndex, 0);
		float float2 = liveEvent.GetFloat(schema, commandIndex, 1);
		List<Entity> entitiesWithTag = Game.Instance.LiveEventMonobehaviour.GetEntitiesWithTag(@string);
		if (entitiesWithTag != null)
		{
			foreach (Entity entity in entitiesWithTag)
			{
				entity.PlayAnimation(string2, @float, 0, 0f, float2);
			}
		}
	}
}
