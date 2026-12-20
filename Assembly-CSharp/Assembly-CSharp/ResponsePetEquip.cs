using System;

// Token: 0x0200053E RID: 1342
public class ResponsePetEquip : Response
{
	// Token: 0x06002203 RID: 8707 RVA: 0x000CBAD2 File Offset: 0x000C9CD2
	public ResponsePetEquip()
	{
		this.type = 17;
		this.cmd = 19;
	}

	// Token: 0x06002204 RID: 8708 RVA: 0x000CBAEA File Offset: 0x000C9CEA
	public ResponsePetEquip(int entityID, EquipItem petEquipItem)
	{
		this.type = 17;
		this.cmd = 19;
		this.EntityID = entityID;
		this.PetEquipItem = petEquipItem;
	}

	// Token: 0x04001F10 RID: 7952
	public int EntityID;

	// Token: 0x04001F11 RID: 7953
	public EquipItem PetEquipItem;
}
