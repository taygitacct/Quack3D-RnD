using System;
using System.Collections.Generic;

// Token: 0x020004C4 RID: 1220
public class ResponseCombatEffectPulse : Response
{
	// Token: 0x04001D3C RID: 7484
	public int code;

	// Token: 0x04001D3D RID: 7485
	public Entity.Type casterType;

	// Token: 0x04001D3E RID: 7486
	public int casterID;

	// Token: 0x04001D3F RID: 7487
	public List<Entity.Type> targetTypes;

	// Token: 0x04001D40 RID: 7488
	public List<int> targetIDs;

	// Token: 0x04001D41 RID: 7489
	public int effectTemplateID;

	// Token: 0x04001D42 RID: 7490
	public List<ComEntityUpdate> entityUpdates;
}
