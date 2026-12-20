using System;
using System.Collections.Generic;

// Token: 0x020003BD RID: 957
public class MachineSpellTemplate
{
	// Token: 0x04001866 RID: 6246
	public int ID;

	// Token: 0x04001867 RID: 6247
	public string name;

	// Token: 0x04001868 RID: 6248
	public string impactFX;

	// Token: 0x04001869 RID: 6249
	public List<SpellCamShake> camShakes = new List<SpellCamShake>
	{
		new SpellCamShake
		{
			target = SpellCamShake.Target.Caster,
			trigger = SpellCamShake.Trigger.Impact,
			multiplier = 1f,
			style = SpellCamShake.Style.Random
		}
	};

	// Token: 0x0400186A RID: 6250
	public float damageMult = 1f;

	// Token: 0x0400186B RID: 6251
	public bool isHarmful;
}
