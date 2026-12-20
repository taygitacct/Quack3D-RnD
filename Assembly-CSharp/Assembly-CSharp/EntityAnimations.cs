using System;
using System.Collections.Generic;

// Token: 0x020002FB RID: 763
public static class EntityAnimations
{
	// Token: 0x06001841 RID: 6209 RVA: 0x00096070 File Offset: 0x00094270
	static EntityAnimations()
	{
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Walk",
			priority = 0
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Run",
			priority = 0
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "JumpAttack",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Cast1HLoop",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Cast1",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Cast2",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Cast3",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Cast1H",
			crossfadeSpeed = 0.01f
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "2H_CastForward",
			crossfadeSpeed = 0.01f
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "2H_ChargeLong",
			crossfadeSpeed = 0.01f
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "2H_CastUp",
			crossfadeSpeed = 0.01f
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Attack1",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Attack2",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Attack3",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Hit",
			priority = 2
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Idle",
			priority = 0
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Fight",
			priority = 0
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Stun",
			priority = 10
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Death",
			priority = 999
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Jump",
			priority = 0,
			crossfadeSpeed = 0.05f
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Flip",
			priority = 0,
			crossfadeSpeed = 0.05f
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "Landing",
			priority = 0
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "ExitStrategy",
			priority = 500
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "LayerSwapTo1",
			priority = 500
		});
		EntityAnimations.AddAnimationToMap(new EntityAnimation
		{
			name = "LayerSwapTo2",
			priority = 500
		});
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x00096382 File Offset: 0x00094582
	public static void AddAnimationToMap(EntityAnimation animation)
	{
		if (!EntityAnimations.map.ContainsKey(animation.name))
		{
			EntityAnimations.map.Add(animation.name, animation);
		}
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000963A7 File Offset: 0x000945A7
	public static EntityAnimation Get(string name)
	{
		if (EntityAnimations.map.ContainsKey(name))
		{
			return EntityAnimations.map[name];
		}
		EntityAnimation entityAnimation = new EntityAnimation();
		entityAnimation.name = name;
		entityAnimation.priority = 0;
		EntityAnimations.AddAnimationToMap(entityAnimation);
		return entityAnimation;
	}

	// Token: 0x04001219 RID: 4633
	public const int Hit_Animation_Priority = 2;

	// Token: 0x0400121A RID: 4634
	public const int Auto_Attack_Animation_Priority = 10;

	// Token: 0x0400121B RID: 4635
	public const int Spell_Animation_Priority = 10;

	// Token: 0x0400121C RID: 4636
	public const int Stun_Animation_Priority = 10;

	// Token: 0x0400121D RID: 4637
	public const int Special_Animation_Priority = 500;

	// Token: 0x0400121E RID: 4638
	public const int Death_Animation_Priority = 999;

	// Token: 0x0400121F RID: 4639
	private static Dictionary<string, EntityAnimation> map = new Dictionary<string, EntityAnimation>();

	// Token: 0x04001220 RID: 4640
	public const string Move_Run = "Run";

	// Token: 0x04001221 RID: 4641
	public const string Move_Walk = "Walk";

	// Token: 0x04001222 RID: 4642
	public const string Move_Jump_Default = "Jump";

	// Token: 0x04001223 RID: 4643
	public const string Move_Jump_Flip = "Flip";

	// Token: 0x04001224 RID: 4644
	public const string Move_Land = "Landing";

	// Token: 0x04001225 RID: 4645
	public const string Pc_Melee_JumpAttack = "JumpAttack";

	// Token: 0x04001226 RID: 4646
	public const string Pc_Cast1h = "Cast1HLoop";

	// Token: 0x04001227 RID: 4647
	public const string Pc_Cast_1 = "Cast1";

	// Token: 0x04001228 RID: 4648
	public const string Pc_Cast_2 = "Cast2";

	// Token: 0x04001229 RID: 4649
	public const string Pc_Cast_3 = "Cast3";

	// Token: 0x0400122A RID: 4650
	public const string Melee_1 = "Attack1";

	// Token: 0x0400122B RID: 4651
	public const string Melee_2 = "Attack2";

	// Token: 0x0400122C RID: 4652
	public const string Melee_3 = "Attack3";

	// Token: 0x0400122D RID: 4653
	public const string React_Hit = "Hit";

	// Token: 0x0400122E RID: 4654
	public const string State_Idle = "Idle";

	// Token: 0x0400122F RID: 4655
	public const string State_Combat = "Fight";

	// Token: 0x04001230 RID: 4656
	public const string State_Death = "Death";

	// Token: 0x04001231 RID: 4657
	public const string State_Stun = "Stun";

	// Token: 0x04001232 RID: 4658
	public const string Special_Daitengu = "ExitStrategy";

	// Token: 0x04001233 RID: 4659
	public const string LayerSwapTo1 = "LayerSwapTo1";

	// Token: 0x04001234 RID: 4660
	public const string LayerSwapTo2 = "LayerSwapTo2";
}
