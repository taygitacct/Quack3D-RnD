using System;

// Token: 0x02000288 RID: 648
public static class MovementUtil
{
	// Token: 0x06001205 RID: 4613 RVA: 0x00068EDC File Offset: 0x000670DC
	public static bool IsMoving(this MovementState state)
	{
		return state.IsForward() || state.IsBackward() || state.IsLeftStrafe() || state.IsRightStrafe();
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x00068EFE File Offset: 0x000670FE
	public static bool IsWalking(this MovementState state)
	{
		return (state & MovementState.Walking) == MovementState.Walking;
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00068F08 File Offset: 0x00067108
	public static bool IsStrafeOnly(this MovementState state)
	{
		return (state.IsRightStrafe() || state.IsLeftStrafe()) && !state.IsForward() && !state.IsBackward() && !state.IsRotating();
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00068F35 File Offset: 0x00067135
	public static bool IsRotating(this MovementState state)
	{
		return state.IsLeftRotate() || state.IsRightRotate();
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x00068F47 File Offset: 0x00067147
	public static bool IsForward(this MovementState state)
	{
		return (state & MovementState.Forward) == MovementState.Forward && (state & MovementState.Backward) != MovementState.Backward;
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x00068F5A File Offset: 0x0006715A
	public static bool IsBackward(this MovementState state)
	{
		return (state & MovementState.Backward) == MovementState.Backward && (state & MovementState.Forward) != MovementState.Forward;
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00068F6D File Offset: 0x0006716D
	public static bool IsLeftRotate(this MovementState state)
	{
		return (state & MovementState.LeftRotate) == MovementState.LeftRotate && (state & MovementState.RightRotate) != MovementState.RightRotate;
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x00068F84 File Offset: 0x00067184
	public static bool IsLeftStrafe(this MovementState state)
	{
		return (state & MovementState.LeftStrafe) == MovementState.LeftStrafe && (state & MovementState.RightStrafe) != MovementState.RightStrafe;
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x00068F97 File Offset: 0x00067197
	public static bool IsRightRotate(this MovementState state)
	{
		return (state & MovementState.RightRotate) == MovementState.RightRotate && (state & MovementState.LeftRotate) != MovementState.LeftRotate;
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x00068FAE File Offset: 0x000671AE
	public static bool IsRightStrafe(this MovementState state)
	{
		return (state & MovementState.RightStrafe) == MovementState.RightStrafe && (state & MovementState.LeftStrafe) != MovementState.LeftStrafe;
	}
}
