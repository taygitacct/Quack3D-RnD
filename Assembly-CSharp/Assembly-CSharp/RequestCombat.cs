using System;
using System.ComponentModel;

// Token: 0x02000421 RID: 1057
public class RequestCombat : Request
{
	// Token: 0x06002095 RID: 8341 RVA: 0x000C90BF File Offset: 0x000C72BF
	public RequestCombat(byte combatCommand)
	{
		this.type = 12;
		this.cmd = combatCommand;
	}

	// Token: 0x04001B04 RID: 6916
	public int ID;

	// Token: 0x04001B05 RID: 6917
	[DefaultValue(0)]
	public RequestCombatType rct;

	// Token: 0x04001B06 RID: 6918
	public int spellTemplateID;

	// Token: 0x04001B07 RID: 6919
	public int targetID;

	// Token: 0x04001B08 RID: 6920
	public Entity.Type targetType;

	// Token: 0x04001B09 RID: 6921
	[DefaultValue(0)]
	public long charItemID;

	// Token: 0x04001B0A RID: 6922
	[DefaultValue(0f)]
	public float posX;

	// Token: 0x04001B0B RID: 6923
	[DefaultValue(0f)]
	public float posY;

	// Token: 0x04001B0C RID: 6924
	[DefaultValue(0f)]
	public float posZ;
}
