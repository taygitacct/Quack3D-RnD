using System;
using UnityEngine;

// Token: 0x02000066 RID: 102
public abstract class EntityCollisionTrigger : MonoBehaviour
{
	// Token: 0x0600026F RID: 623 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
	protected bool CheckEntityCollision(Entity entity)
	{
		switch (this.entityCollision)
		{
		case EntityCollision.Player:
			return entity is Player;
		case EntityCollision.Hostile:
			return entity.react == Entity.Reaction.AgroAll || entity.react == Entity.Reaction.AgroOtherKind || entity.react == Entity.Reaction.Hostile;
		case EntityCollision.Friendly:
			return entity.react == Entity.Reaction.Friendly;
		case EntityCollision.All:
			return true;
		case EntityCollision.Neutral:
			return entity.react == Entity.Reaction.Neutral;
		case EntityCollision.Passive:
			return entity.react == Entity.Reaction.Passive;
		case EntityCollision.Client:
			return entity.isMe;
		case EntityCollision.PlayerSummon:
		{
			NPC npc = entity as NPC;
			return npc != null && npc.summoner is Player;
		}
		case EntityCollision.NPCSummon:
		{
			NPC npc2 = entity as NPC;
			return npc2 != null && npc2.summoner is NPC;
		}
		}
		return false;
	}

	// Token: 0x040001E5 RID: 485
	public EntityCollision entityCollision;
}
