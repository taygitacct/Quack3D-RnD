using System;

// Token: 0x02000540 RID: 1344
public class ResponsePetUnequip : Response
{
	// Token: 0x06002207 RID: 8711 RVA: 0x000CBB4E File Offset: 0x000C9D4E
	public ResponsePetUnequip()
	{
		this.type = 17;
		this.cmd = 20;
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x000CBB66 File Offset: 0x000C9D66
	public ResponsePetUnequip(int entityID)
	{
		this.type = 17;
		this.cmd = 20;
		this.EntityID = entityID;
	}

	// Token: 0x04001F14 RID: 7956
	public int EntityID;
}
