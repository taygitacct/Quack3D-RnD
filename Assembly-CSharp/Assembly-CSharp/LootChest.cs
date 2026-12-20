using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020005EA RID: 1514
public class LootChest : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x060025D8 RID: 9688 RVA: 0x000DD376 File Offset: 0x000DB576
	public void Awake()
	{
		LootBags.BagRemoved += this.OnLootDestroyed;
	}

	// Token: 0x060025D9 RID: 9689 RVA: 0x000DD38C File Offset: 0x000DB58C
	private void Start()
	{
		Ray ray = new Ray(base.transform.position, -Vector3.up);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 8f, Layers.MASK_GROUNDTRACK_LOOT))
		{
			Vector3 point = ray.GetPoint(raycastHit.distance);
			base.transform.position = point;
		}
		base.Invoke("Expire", this.loot.Duration);
	}

	// Token: 0x060025DA RID: 9690 RVA: 0x000DD3FA File Offset: 0x000DB5FA
	private void Expire()
	{
		LootBags.RemoveLoot(this.loot.ID);
	}

	// Token: 0x060025DB RID: 9691 RVA: 0x000DD40C File Offset: 0x000DB60C
	public void Init(ComLoot loot)
	{
		this.loot = loot;
		loot.timeStamp = GameTime.realtimeSinceServerStartup;
		LootBags.AddLoot(loot);
	}

	// Token: 0x060025DC RID: 9692 RVA: 0x000DD426 File Offset: 0x000DB626
	public void OnClick(Vector3 hitpoint)
	{
		UILoot.Load(this.loot);
	}

	// Token: 0x060025DD RID: 9693 RVA: 0x000DD433 File Offset: 0x000DB633
	public void OnDoubleClick()
	{
	}

	// Token: 0x060025DE RID: 9694 RVA: 0x000DD435 File Offset: 0x000DB635
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x060025DF RID: 9695 RVA: 0x000DD437 File Offset: 0x000DB637
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x060025E0 RID: 9696 RVA: 0x000DD444 File Offset: 0x000DB644
	private void OnLootDestroyed(int lootID)
	{
		if (this.loot.ID == lootID)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060025E1 RID: 9697 RVA: 0x000DD45F File Offset: 0x000DB65F
	public void OnDestroy()
	{
		LootBags.BagRemoved -= this.OnLootDestroyed;
	}

	// Token: 0x060025E2 RID: 9698 RVA: 0x000DD474 File Offset: 0x000DB674
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= 15f;
	}

	// Token: 0x060025E3 RID: 9699 RVA: 0x000DD4A3 File Offset: 0x000DB6A3
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x060025E4 RID: 9700 RVA: 0x000DD4A6 File Offset: 0x000DB6A6
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x040023B3 RID: 9139
	private ComLoot loot;
}
