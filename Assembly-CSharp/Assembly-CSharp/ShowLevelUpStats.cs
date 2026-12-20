using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200072F RID: 1839
public class ShowLevelUpStats : UIWindow
{
	// Token: 0x06003501 RID: 13569 RVA: 0x00173284 File Offset: 0x00171484
	private void OnEnable()
	{
		this.increaseTo = GameCurves.GetExpectedStatFromLevel((float)Entities.Instance.me.Level) - GameCurves.GetExpectedStatFromLevel((float)(Entities.Instance.me.Level - 1));
		this.increaseTo = Mathf.Round(this.increaseTo);
		this.healthLabel.text = "+" + this.increaseTo.ToString();
		this.attackLabel.text = "+" + this.increaseTo.ToString();
		this.armorLabel.text = "+" + this.increaseTo.ToString();
		this.critLabel.text = "+" + this.increaseTo.ToString();
		this.evasionLabel.text = "+" + this.increaseTo.ToString();
		this.hasteLabel.text = "+" + this.increaseTo.ToString();
		this.lockIcon.SetActive(false);
		if (Entities.Instance.me.Level < 4)
		{
			this.Chest.color = new Color32(168, 168, 168, byte.MaxValue);
			this.lockIcon.SetActive(true);
			this.treasureChestText.text = "Start Earning Chests at Level 4!";
		}
	}

	// Token: 0x06003502 RID: 13570 RVA: 0x001733F8 File Offset: 0x001715F8
	private void Start()
	{
		base.Init();
	}

	// Token: 0x06003503 RID: 13571 RVA: 0x00173400 File Offset: 0x00171600
	public void ShakeCamera()
	{
		Game.Instance.camController.PlayCameraShake(SpellCamShake.Style.Jitter, 1f, 0.1f);
		AudioManager.PlaySfx("SFX_StatIncrease");
	}

	// Token: 0x06003504 RID: 13572 RVA: 0x00173426 File Offset: 0x00171626
	public void ShakeCameraHard()
	{
		Game.Instance.camController.PlayCameraShake(SpellCamShake.Style.Jitter, 1.2f, 0.3f);
		AudioManager.PlaySfx("Chest_Catch_Heavy");
	}

	// Token: 0x06003505 RID: 13573 RVA: 0x0017344C File Offset: 0x0017164C
	public void PlayAuraSound()
	{
		this.chestAura.Play();
	}

	// Token: 0x06003506 RID: 13574 RVA: 0x00173459 File Offset: 0x00171659
	public override void Close()
	{
		base.Close();
	}

	// Token: 0x06003507 RID: 13575 RVA: 0x00173461 File Offset: 0x00171661
	public void ShowTreausreChestShop()
	{
		if (Entities.Instance.me.Level >= 4)
		{
			UIWindow.ClearWindows();
			UIPreviewLoot.LoadShop(114);
		}
	}

	// Token: 0x040032A8 RID: 12968
	public UILabel healthLabel;

	// Token: 0x040032A9 RID: 12969
	public UILabel attackLabel;

	// Token: 0x040032AA RID: 12970
	public UILabel armorLabel;

	// Token: 0x040032AB RID: 12971
	public UILabel critLabel;

	// Token: 0x040032AC RID: 12972
	public UILabel evasionLabel;

	// Token: 0x040032AD RID: 12973
	public UILabel hasteLabel;

	// Token: 0x040032AE RID: 12974
	public GameObject lockIcon;

	// Token: 0x040032AF RID: 12975
	public UISprite Chest;

	// Token: 0x040032B0 RID: 12976
	public UILabel treasureChestText;

	// Token: 0x040032B1 RID: 12977
	public AudioSource chestAura;

	// Token: 0x040032B2 RID: 12978
	private float increaseTo;
}
