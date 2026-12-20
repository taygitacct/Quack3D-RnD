using System;
using System.Collections.Generic;

// Token: 0x0200051E RID: 1310
public class ResponseMachineSpell : Response
{
	// Token: 0x04001EC7 RID: 7879
	public int SpellId;

	// Token: 0x04001EC8 RID: 7880
	public List<ComEntityUpdate> EntityUpdates = new List<ComEntityUpdate>();
}
