using System;
using System.Collections.Generic;

// Token: 0x02000569 RID: 1385
public class ResponseSpellTemplates : Response
{
	// Token: 0x06002237 RID: 8759 RVA: 0x000CBF65 File Offset: 0x000CA165
	public ResponseSpellTemplates()
	{
		this.type = 14;
	}

	// Token: 0x04001F82 RID: 8066
	public List<SpellTemplate> list = new List<SpellTemplate>();
}
