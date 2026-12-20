using System;

// Token: 0x02000287 RID: 647
[Flags]
public enum MovementState : byte
{
	// Token: 0x04000D54 RID: 3412
	None = 0,
	// Token: 0x04000D55 RID: 3413
	Forward = 1,
	// Token: 0x04000D56 RID: 3414
	Backward = 2,
	// Token: 0x04000D57 RID: 3415
	LeftStrafe = 4,
	// Token: 0x04000D58 RID: 3416
	RightStrafe = 8,
	// Token: 0x04000D59 RID: 3417
	LeftRotate = 16,
	// Token: 0x04000D5A RID: 3418
	RightRotate = 32,
	// Token: 0x04000D5B RID: 3419
	Walking = 64,
	// Token: 0x04000D5C RID: 3420
	Jumping = 128
}
