using System;
using System.Collections.Generic;

// Token: 0x02000568 RID: 1384
public class ResponseSpellCooldowns : Response
{
	// Token: 0x06002235 RID: 8757 RVA: 0x000CBF3F File Offset: 0x000CA13F
	public ResponseSpellCooldowns()
	{
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000CBF47 File Offset: 0x000CA147
	public ResponseSpellCooldowns(List<SpellCooldown> cooldowns)
	{
		this.type = 26;
		this.cmd = 4;
		this.cooldowns = cooldowns;
	}

	// Token: 0x04001F81 RID: 8065
	public List<SpellCooldown> cooldowns;
}
