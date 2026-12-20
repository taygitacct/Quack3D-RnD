using System;
using System.Collections.Generic;

// Token: 0x02000527 RID: 1319
public class ResponseMovePath : Response
{
	// Token: 0x04001ED9 RID: 7897
	public int ID;

	// Token: 0x04001EDA RID: 7898
	public List<ComVector3> Path;

	// Token: 0x04001EDB RID: 7899
	public float StartTS;

	// Token: 0x04001EDC RID: 7900
	public float Speed;

	// Token: 0x04001EDD RID: 7901
	public ResponseMovePath.PathType PathingType;

	// Token: 0x04001EDE RID: 7902
	public string Animations;

	// Token: 0x04001EDF RID: 7903
	public bool SequentialAnimations;

	// Token: 0x04001EE0 RID: 7904
	public bool UseRotation;

	// Token: 0x04001EE1 RID: 7905
	public int RotationY;

	// Token: 0x02000B7F RID: 2943
	public enum PathType
	{
		// Token: 0x0400478F RID: 18319
		Move,
		// Token: 0x04004790 RID: 18320
		Knockback,
		// Token: 0x04004791 RID: 18321
		Summon,
		// Token: 0x04004792 RID: 18322
		Sync
	}
}
