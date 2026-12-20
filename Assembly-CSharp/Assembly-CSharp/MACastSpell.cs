using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000132 RID: 306
[AddComponentMenu("Interactivity/Machine Actions/MA Cast Spell")]
public class MACastSpell : ListenerAction
{
	// Token: 0x040003E3 RID: 995
	public int SpellId;

	// Token: 0x040003E4 RID: 996
	public MachineSpellMode SpellMode;

	// Token: 0x040003E5 RID: 997
	[Range(1f, 100f)]
	[FormerlySerializedAs("Level")]
	public int SpellModeValue;

	// Token: 0x040003E6 RID: 998
	public float CastAsLevelMultiplier = 1f;

	// Token: 0x040003E7 RID: 999
	public bool IsAOE;

	// Token: 0x040003E8 RID: 1000
	public CombatSolver.MachineTargetType TargetType;
}
