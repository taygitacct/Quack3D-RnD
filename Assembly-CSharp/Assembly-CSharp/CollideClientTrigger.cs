using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000EB RID: 235
[AddComponentMenu("Interactivity/Client Triggers/Collide Client Trigger")]
public class CollideClientTrigger : ClientTrigger
{
	// Token: 0x060003E2 RID: 994 RVA: 0x000148CC File Offset: 0x00012ACC
	public void OnTriggerEnter(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && this.CheckEntityCollision(component.Entity))
		{
			if (this.Mode == CollisionMode.Enter)
			{
				this.Trigger(true);
			}
			if (this.soundTrackID > 0)
			{
				base.StartCoroutine(SoundTracks.Instance.Play(this.soundTrackID, false));
			}
		}
	}

	// Token: 0x060003E3 RID: 995 RVA: 0x0001492C File Offset: 0x00012B2C
	public void OnTriggerExit(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && this.CheckEntityCollision(component.Entity))
		{
			if (this.Mode == CollisionMode.Exit)
			{
				this.Trigger(true);
			}
			else if (this.Mode == CollisionMode.Stay)
			{
				this.currentDuration = 0f;
				ProgressBar.Hide();
			}
			if (this.soundTrackID > 0)
			{
				base.StartCoroutine(SoundTracks.Instance.Play(Game.Instance.AreaData.SoundTrackID, false));
			}
		}
	}

	// Token: 0x060003E4 RID: 996 RVA: 0x000149B4 File Offset: 0x00012BB4
	public void OnTriggerStay(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && this.CheckEntityCollision(component.Entity) && this.Mode == CollisionMode.Stay)
		{
			this.currentDuration += Time.deltaTime;
			ProgressBar.Show(this.currentDuration / this.StayDuration, "Interacting...");
			if (this.currentDuration > this.StayDuration)
			{
				this.Trigger(true);
				ProgressBar.Hide();
			}
		}
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x00014A30 File Offset: 0x00012C30
	private bool CheckEntityCollision(Entity entity)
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
		case EntityCollision.TargetNPC:
			return entity is NPC && this.collisionTargets.Contains((entity as NPC).Spawn);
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
		default:
			return false;
		}
	}

	// Token: 0x0400032A RID: 810
	public CollisionMode Mode;

	// Token: 0x0400032B RID: 811
	public EntityCollision entityCollision = EntityCollision.Client;

	// Token: 0x0400032C RID: 812
	public List<NPCSpawn> collisionTargets = new List<NPCSpawn>();

	// Token: 0x0400032D RID: 813
	public float StayDuration;

	// Token: 0x0400032E RID: 814
	public int soundTrackID;

	// Token: 0x0400032F RID: 815
	private float currentDuration;
}
