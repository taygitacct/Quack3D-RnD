using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000343 RID: 835
public class Sheathing
{
	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06001C6C RID: 7276 RVA: 0x000B1733 File Offset: 0x000AF933
	public static Sheathing Instance
	{
		get
		{
			if (Sheathing.instance == null)
			{
				Sheathing.instance = new Sheathing();
				Sheathing.instance.Init();
			}
			return Sheathing.instance;
		}
	}

	// Token: 0x06001C6D RID: 7277 RVA: 0x000B1755 File Offset: 0x000AF955
	public void Init()
	{
		SettingsManager.AutoSheathingUpdated += this.OnAutoSheathingUpdated;
	}

	// Token: 0x06001C6E RID: 7278 RVA: 0x000B1768 File Offset: 0x000AF968
	private void OnAutoSheathingUpdated(bool value)
	{
		if (Entities.Instance.me != null)
		{
			this.SendSheathingRequest(Entities.Instance.me.IsSheathed);
		}
	}

	// Token: 0x06001C6F RID: 7279 RVA: 0x000B178C File Offset: 0x000AF98C
	public void Toggle()
	{
		DateTime dateTime = this.lastToggle;
		if (this.lastToggle > DateTime.UtcNow)
		{
			return;
		}
		ChatCommands.RunCommand("/sheathe");
		this.lastToggle = DateTime.UtcNow.AddSeconds(0.5);
	}

	// Token: 0x06001C70 RID: 7280 RVA: 0x000B17DC File Offset: 0x000AF9DC
	public void SendSheathingRequest(bool sheathe)
	{
		RequestSheathing requestSheathing = new RequestSheathing();
		requestSheathing.sheathe = sheathe;
		requestSheathing.autoResheathe = SettingsManager.AutoSheatheWeapons;
		AEC.getInstance().sendRequest(requestSheathing);
	}

	// Token: 0x06001C71 RID: 7281 RVA: 0x000B1814 File Offset: 0x000AFA14
	public void AddSheatheTypes(List<SheathType> sheathTypes)
	{
		try
		{
			Sheathing.map = sheathTypes.ToDictionary((SheathType x) => x.WeaponMountType);
			foreach (SheathType sheathType in sheathTypes)
			{
				EntityAnimation animation = new EntityAnimation
				{
					name = sheathType.SheatheAnimation,
					priority = 0,
					canMix = true,
					animationType = EntityAnimation.Type.SHEATHING
				};
				EntityAnimation entityAnimation = new EntityAnimation();
				entityAnimation.name = sheathType.UnsheatheAnimation;
				entityAnimation.priority = 0;
				entityAnimation.canMix = true;
				entityAnimation.animationType = EntityAnimation.Type.UNSHEATHING;
				EntityAnimations.AddAnimationToMap(animation);
				EntityAnimations.AddAnimationToMap(entityAnimation);
			}
		}
		catch (Exception exception)
		{
			Debug.LogError("Could not add sheathing animations");
			Debug.LogException(exception);
			Sheathing.map = null;
		}
	}

	// Token: 0x06001C72 RID: 7282 RVA: 0x000B1904 File Offset: 0x000AFB04
	public void Reset(Player player)
	{
		PlayerAssetController playerAssetController = player.assetController as PlayerAssetController;
		if (playerAssetController == null)
		{
			return;
		}
		playerAssetController.SetWeaponsMounted(SettingsManager.AutoSheatheWeapons);
	}

	// Token: 0x06001C73 RID: 7283 RVA: 0x000B1938 File Offset: 0x000AFB38
	public void Sheathe(Player player, bool sheathe)
	{
		if (player == null || player.IsSheathed == sheathe)
		{
			return;
		}
		player.IsSheathed = sheathe;
		try
		{
			PlayerAssetController playerAssetController = player.assetController as PlayerAssetController;
			if (playerAssetController == null)
			{
				playerAssetController = player.playerAssetController;
			}
			if (!(playerAssetController == null))
			{
				playerAssetController.DestroyEmoteFx();
				SheathType sheathingType = this.GetSheathingType(playerAssetController.GetMountingType());
				if (sheathingType != null)
				{
					if (sheathe)
					{
						if (!player.PlayAnimation(EntityAnimations.Get(sheathingType.SheatheAnimation), 0f, false, 1f, -1f))
						{
							playerAssetController.SetWeaponsMounted(true);
						}
					}
					else if (!player.PlayAnimation(EntityAnimations.Get(sheathingType.UnsheatheAnimation), 0f, false, 1f, -1f))
					{
						playerAssetController.SetWeaponsMounted(false);
					}
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogError("Could not sheathe weapons");
			Debug.LogException(exception);
		}
	}

	// Token: 0x06001C74 RID: 7284 RVA: 0x000B1A18 File Offset: 0x000AFC18
	public SheathType GetSheathingType(Sheathing.Type weaponMountType)
	{
		if (Sheathing.map == null || weaponMountType == Sheathing.Type.None)
		{
			return null;
		}
		SheathType result;
		if (Sheathing.map.TryGetValue(weaponMountType, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x0400159B RID: 5531
	private static Sheathing instance;

	// Token: 0x0400159C RID: 5532
	public DateTime lastToggle;

	// Token: 0x0400159D RID: 5533
	private static Dictionary<Sheathing.Type, SheathType> map;

	// Token: 0x02000B14 RID: 2836
	public enum Type
	{
		// Token: 0x04004481 RID: 17537
		OneHanded,
		// Token: 0x04004482 RID: 17538
		DualWield,
		// Token: 0x04004483 RID: 17539
		Bow,
		// Token: 0x04004484 RID: 17540
		Guns,
		// Token: 0x04004485 RID: 17541
		None
	}
}
