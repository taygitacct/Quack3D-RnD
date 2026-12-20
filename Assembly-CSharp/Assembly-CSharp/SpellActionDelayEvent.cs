using System;
using Assets.Scripts.Game;

// Token: 0x0200033E RID: 830
public class SpellActionDelayEvent : SequencedEvent
{
	// Token: 0x04001582 RID: 5506
	public KeyframeSpellData frameData;

	// Token: 0x04001583 RID: 5507
	public SpellAction spellAction;

	// Token: 0x04001584 RID: 5508
	public Entity.ImpactSource impactSource;
}
