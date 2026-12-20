using System;
using System.Collections.Generic;
using Assets.Scripts.Game;

// Token: 0x020002EA RID: 746
public class DamageMod
{
	// Token: 0x04001133 RID: 4403
	public DamageMod.Type type;

	// Token: 0x04001134 RID: 4404
	public CombatSolver.DamageSource source;

	// Token: 0x04001135 RID: 4405
	public DamageMod.Direction direction;

	// Token: 0x04001136 RID: 4406
	public float multiplier;

	// Token: 0x04001137 RID: 4407
	public List<SpellRequirement> requirements = new List<SpellRequirement>();

	// Token: 0x02000A96 RID: 2710
	public enum Type
	{
		// Token: 0x04004295 RID: 17045
		Damage,
		// Token: 0x04004296 RID: 17046
		Healing
	}

	// Token: 0x02000A97 RID: 2711
	public enum Direction
	{
		// Token: 0x04004298 RID: 17048
		Outgoing,
		// Token: 0x04004299 RID: 17049
		Incoming
	}
}
