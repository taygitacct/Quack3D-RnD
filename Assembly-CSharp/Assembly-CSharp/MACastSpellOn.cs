using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000133 RID: 307
[AddComponentMenu("Interactivity/Machine Actions/MA Cast Spell On")]
public class MACastSpellOn : ListenerAction
{
	// Token: 0x040003E9 RID: 1001
	public int SpellId;

	// Token: 0x040003EA RID: 1002
	public MachineSpellMode SpellMode;

	// Token: 0x040003EB RID: 1003
	[Range(1f, 100f)]
	[FormerlySerializedAs("Level")]
	public int SpellModeValue;

	// Token: 0x040003EC RID: 1004
	public float CastAsLevelMultiplier = 1f;

	// Token: 0x040003ED RID: 1005
	public NPCSpawn Target;
}
