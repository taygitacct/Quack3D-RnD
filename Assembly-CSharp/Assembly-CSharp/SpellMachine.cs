using System;

// Token: 0x020001A1 RID: 417
public abstract class SpellMachine : OwnerMachine
{
	// Token: 0x040005C7 RID: 1479
	public MachineSpellType spell = MachineSpellType.Attack;

	// Token: 0x040005C8 RID: 1480
	public MachineSpellMode spellMode;

	// Token: 0x040005C9 RID: 1481
	public int spellValue = 1;

	// Token: 0x040005CA RID: 1482
	public float castAsLevelMultiplier = 1f;

	// Token: 0x040005CB RID: 1483
	public bool isAoE;

	// Token: 0x040005CC RID: 1484
	public float radius = 7f;

	// Token: 0x040005CD RID: 1485
	public CombatSolver.MachineTargetType target;
}
