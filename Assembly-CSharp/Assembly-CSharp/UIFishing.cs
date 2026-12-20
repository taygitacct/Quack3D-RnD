using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200066A RID: 1642
public class UIFishing : MonoBehaviour
{
	// Token: 0x06002C17 RID: 11287 RVA: 0x0011823C File Offset: 0x0011643C
	public void Awake()
	{
		this.root.SetActive(false);
		UIEventListener uieventListener = UIEventListener.Get(this.buttonFish.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x0011827C File Offset: 0x0011647C
	public void Update()
	{
		if (this.miniGameActive)
		{
			this.countdown -= Time.deltaTime;
			if (this.countdown <= 0f)
			{
				this.OnClick(null);
				return;
			}
			this.UpdateTimeFill();
			this.UpdateMarkerRotation();
			this.UpdateMarkerColor();
		}
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x001182CA File Offset: 0x001164CA
	public void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.buttonFish.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x00118300 File Offset: 0x00116500
	public void Init(ResourceMachine machine, RarityType rodRarity, RarityType itemRarity)
	{
		this.miniGameActive = true;
		this.root.SetActive(true);
		this.countdown = 30f;
		this.machine = machine;
		this.itemRarity = itemRarity;
		this.rodRarity = rodRarity;
		this.labelNodePower.text = machine.power.ToString();
		this.DetermineSpriteColor();
		this.DetermineGoalFill();
		this.DetermineGoalPosts();
		this.DetermineMarkerLocation();
		this.DetermineSnapRange();
		this.DetermineSpeedRange();
		this.DetermineTimeRange();
		this.GenerateNextRotation();
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x00118386 File Offset: 0x00116586
	public void Close()
	{
		this.miniGameActive = false;
		this.elapsed = 0f;
		this.countdown = 30f;
		this.root.SetActive(false);
		this.machine = null;
		UITutorialPopup.Clear();
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x001183BD File Offset: 0x001165BD
	private void OnClick(GameObject go)
	{
		if (this.IsInGoal())
		{
			this.machine.CollectResource();
			if (!this.HasFinishedTutorial() && this.IsTutorialComplete())
			{
				this.CompleteTutorial();
			}
		}
		else
		{
			this.machine.DropResource();
		}
		this.Close();
	}

	// Token: 0x06002C1D RID: 11293 RVA: 0x001183FB File Offset: 0x001165FB
	private void GenerateNextRotation()
	{
		this.CalculateNextAngle();
		this.CalculateNextSpeed();
		this.CalculateNextTime();
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x00118410 File Offset: 0x00116610
	private void CalculateNextAngle()
	{
		float num = UnityEngine.Random.Range(0.1f, 179.9f);
		float num2 = this.markerAngle - num;
		if (Mathf.Approximately(num2, 0f))
		{
			num += ((UnityEngine.Random.Range(0f, 1f) > 0.5f) ? 15f : -15f);
		}
		if (num2 > -15f && num2 > 0f)
		{
			num -= 15f;
		}
		else if (num2 < 15f && num2 < 0f)
		{
			num += 15f;
		}
		if (num < 0.1f)
		{
			num = 0.1f;
		}
		else if (num > 179.9f)
		{
			num = 179.9f;
		}
		if (num > this.markerAngle)
		{
			this.markerPivot.localScale = new Vector3(-1f, 1f, 1f);
		}
		else if (num < this.markerAngle)
		{
			this.markerPivot.localScale = new Vector3(1f, 1f, 1f);
		}
		this.targetRotation = Quaternion.Euler(0f, 0f, num);
	}

	// Token: 0x06002C1F RID: 11295 RVA: 0x00118520 File Offset: 0x00116720
	private void CalculateNextSpeed()
	{
		this.speed = UnityEngine.Random.Range(this.speedMin, this.speedMax) * this.speedModifier;
		if (this.snapRate <= UnityEngine.Random.Range(0f, 1f))
		{
			this.speed *= UnityEngine.Random.Range(this.snapMin, this.snapMax);
		}
	}

	// Token: 0x06002C20 RID: 11296 RVA: 0x00118580 File Offset: 0x00116780
	private void CalculateNextTime()
	{
		this.time = UnityEngine.Random.Range(this.timeMin, this.timeMax);
	}

	// Token: 0x06002C21 RID: 11297 RVA: 0x00118599 File Offset: 0x00116799
	private void CompleteTutorial()
	{
		Game.Instance.SendBitFlagUpdateRequest("ic2", 47, true);
		Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + "You received the Fish Fry title![-]");
		FancyNotification.ShowText("Trade Skill Title Unlocked!", "You received the Fish Fry title!");
	}

	// Token: 0x06002C22 RID: 11298 RVA: 0x001185D8 File Offset: 0x001167D8
	private void DetermineGoalFill()
	{
		float num = 1f;
		float num2 = 1f;
		switch (this.itemRarity)
		{
		case RarityType.Common:
			num = 1f;
			break;
		case RarityType.Uncommon:
			num = 0.97f;
			break;
		case RarityType.Rare:
			num = 0.92f;
			break;
		case RarityType.Epic:
			num = 0.86f;
			break;
		case RarityType.Legendary:
			num = 0.75f;
			break;
		}
		switch (this.rodRarity)
		{
		case RarityType.Common:
			num2 = 1f;
			break;
		case RarityType.Uncommon:
			num2 = 1.02f;
			break;
		case RarityType.Rare:
			num2 = 1.05f;
			break;
		case RarityType.Epic:
			num2 = 1.09f;
			break;
		case RarityType.Legendary:
			num2 = 1.12f;
			break;
		}
		this.spriteGoal.fillAmount = 0.15f * num * num2;
	}

	// Token: 0x06002C23 RID: 11299 RVA: 0x0011869C File Offset: 0x0011689C
	private void DetermineGoalPosts()
	{
		this.goalPivot.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0.1f, 179.9f - this.spriteGoal.fillAmount * 360f));
		this.goalAngleNear = this.goalPivot.localRotation.eulerAngles.z;
		this.goalAngleFar = this.goalAngleNear + this.spriteGoal.fillAmount * 360f;
		this.goalNearPivot.localRotation = Quaternion.Euler(0f, 0f, this.goalAngleNear);
		this.goalFarPivot.localRotation = Quaternion.Euler(0f, 0f, this.goalAngleFar);
	}

	// Token: 0x06002C24 RID: 11300 RVA: 0x00118760 File Offset: 0x00116960
	private void DetermineMarkerLocation()
	{
		this.markerPivot.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0.1f, 179.9f));
		this.currentRotation = this.markerPivot.localRotation;
		this.markerAngle = this.markerPivot.localRotation.eulerAngles.z;
		if (this.IsInGoal())
		{
			this.DetermineMarkerLocation();
		}
	}

	// Token: 0x06002C25 RID: 11301 RVA: 0x001187D4 File Offset: 0x001169D4
	private void DetermineSnapRange()
	{
		switch (this.itemRarity)
		{
		case RarityType.Common:
			this.snapMin = 1.02f;
			this.snapMax = 1.06f;
			this.snapRate = 0.019f;
			return;
		case RarityType.Uncommon:
			this.snapMin = 1.05f;
			this.snapMax = 1.11f;
			this.snapRate = 0.0031f;
			return;
		case RarityType.Rare:
			this.snapMin = 1.08f;
			this.snapMax = 1.15f;
			this.snapRate = 0.052f;
			return;
		case RarityType.Epic:
			this.snapMin = 1.13f;
			this.snapMax = 1.19f;
			this.snapRate = 0.065f;
			return;
		case RarityType.Legendary:
			this.snapMin = 1.18f;
			this.snapMax = 1.26f;
			this.snapRate = 0.086f;
			return;
		default:
			return;
		}
	}

	// Token: 0x06002C26 RID: 11302 RVA: 0x001188B0 File Offset: 0x00116AB0
	private void DetermineSpeedRange()
	{
		switch (this.itemRarity)
		{
		case RarityType.Common:
			this.speedMin = 2f;
			this.speedMax = 3.2f;
			break;
		case RarityType.Uncommon:
			this.speedMin = 2.4f;
			this.speedMax = 4f;
			break;
		case RarityType.Rare:
			this.speedMin = 3.1f;
			this.speedMax = 5.4f;
			break;
		case RarityType.Epic:
			this.speedMin = 3.9f;
			this.speedMax = 6.1f;
			break;
		case RarityType.Legendary:
			this.speedMin = 4.8f;
			this.speedMax = 8f;
			break;
		}
		switch (this.rodRarity)
		{
		case RarityType.Common:
			this.speedModifier = 1f;
			return;
		case RarityType.Uncommon:
			this.speedModifier = 0.94f;
			return;
		case RarityType.Rare:
			this.speedModifier = 0.88f;
			return;
		case RarityType.Epic:
			this.speedModifier = 0.79f;
			return;
		case RarityType.Legendary:
			this.speedModifier = 0.69f;
			return;
		default:
			return;
		}
	}

	// Token: 0x06002C27 RID: 11303 RVA: 0x001189B8 File Offset: 0x00116BB8
	private void DetermineSpriteColor()
	{
		switch (this.itemRarity)
		{
		case RarityType.Common:
			this.normal = new Color(0.52f, 0.52f, 0.52f, 1f);
			this.highlight = new Color(0.92f, 0.92f, 0.92f, 1f);
			break;
		case RarityType.Uncommon:
			this.normal = new Color(0.26f, 0.52f, 0.11f, 1f);
			this.highlight = new Color(0.41f, 0.75f, 0.19f, 1f);
			break;
		case RarityType.Rare:
			this.normal = new Color(0f, 0.23f, 0.7f, 1f);
			this.highlight = new Color(0f, 0.42f, 1f, 1f);
			break;
		case RarityType.Epic:
			this.normal = new Color(0.39f, 0f, 0.79f, 1f);
			this.highlight = new Color(0.51f, 0f, 1f, 1f);
			break;
		case RarityType.Legendary:
			this.normal = new Color(0.62f, 0.36f, 0f, 1f);
			this.highlight = new Color(0.88f, 0.55f, 0f, 1f);
			break;
		}
		this.spriteGoal.color = this.highlight;
		this.spriteTime.color = Color.green;
	}

	// Token: 0x06002C28 RID: 11304 RVA: 0x00118B54 File Offset: 0x00116D54
	private void DetermineTimeRange()
	{
		switch (this.itemRarity)
		{
		case RarityType.Common:
			this.timeMin = 4f;
			this.timeMax = 8f;
			return;
		case RarityType.Uncommon:
			this.timeMin = 3.5f;
			this.timeMax = 7.4f;
			return;
		case RarityType.Rare:
			this.timeMin = 3.1f;
			this.timeMax = 6.8f;
			return;
		case RarityType.Epic:
			this.timeMin = 2.7f;
			this.timeMax = 6.1f;
			return;
		case RarityType.Legendary:
			this.timeMin = 2.2f;
			this.timeMax = 4.8f;
			return;
		default:
			return;
		}
	}

	// Token: 0x06002C29 RID: 11305 RVA: 0x00118BF8 File Offset: 0x00116DF8
	private void UpdateMarkerColor()
	{
		this.markerAngle = this.markerPivot.localRotation.eulerAngles.z;
		if (this.IsInGoal())
		{
			this.spriteFish.color = this.highlight;
			if (!this.HasFinishedTutorial())
			{
				if (!UITutorialPopup.IsPopupShown(Tutorial.FishingCatch))
				{
					this.speed /= 2f;
					UITutorialPopup.Clear();
					UITutorialPopup.Show(Tutorial.FishingCatch, null, -1f);
				}
				if (this.countdown <= 20f)
				{
					this.Pause();
					return;
				}
			}
		}
		else
		{
			this.spriteFish.color = this.normal;
			if (!this.HasFinishedTutorial() && !UITutorialPopup.IsPopupShown(Tutorial.FishingWait))
			{
				this.speed *= 2f;
				UITutorialPopup.Clear();
				UITutorialPopup.Show(Tutorial.FishingWait, null, -1f);
			}
		}
	}

	// Token: 0x06002C2A RID: 11306 RVA: 0x00118CD0 File Offset: 0x00116ED0
	private void UpdateMarkerRotation()
	{
		this.elapsed += Time.deltaTime * this.speed;
		this.markerPivot.localRotation = Quaternion.Slerp(this.currentRotation, this.targetRotation, this.elapsed / this.time);
		if (this.elapsed >= this.time)
		{
			this.elapsed = 0f;
			this.currentRotation = this.targetRotation;
			this.GenerateNextRotation();
		}
	}

	// Token: 0x06002C2B RID: 11307 RVA: 0x00118D4C File Offset: 0x00116F4C
	private void UpdateTimeFill()
	{
		this.spriteTime.fillAmount = this.countdown / 30f * 0.2f;
		if ((double)this.spriteTime.fillAmount >= 0.1)
		{
			this.spriteTime.color += new Color(Time.deltaTime / 15f, 0f, 0f);
			if (this.spriteTime.color.r >= 1f)
			{
				this.spriteTime.color = new Color(1f, 1f, 0f);
				return;
			}
		}
		else
		{
			this.spriteTime.color -= new Color(0f, Time.deltaTime / 15f, 0f);
			if (this.spriteTime.color.g <= 0f)
			{
				this.spriteTime.color = new Color(1f, 0f, 0f);
			}
		}
	}

	// Token: 0x06002C2C RID: 11308 RVA: 0x00118E5D File Offset: 0x0011705D
	private bool IsInGoal()
	{
		return this.markerAngle >= this.goalAngleNear && this.markerAngle <= this.goalAngleFar;
	}

	// Token: 0x06002C2D RID: 11309 RVA: 0x00118E80 File Offset: 0x00117080
	private bool IsTutorialComplete()
	{
		return Session.MyPlayerData.tradeSkillXP[TradeSkillType.Fishing] >= 35;
	}

	// Token: 0x06002C2E RID: 11310 RVA: 0x00118E99 File Offset: 0x00117099
	private bool HasFinishedTutorial()
	{
		return Session.MyPlayerData.CheckBitFlag("ic2", 47);
	}

	// Token: 0x06002C2F RID: 11311 RVA: 0x00118EAC File Offset: 0x001170AC
	private void Pause()
	{
		this.miniGameActive = false;
	}

	// Token: 0x040029F0 RID: 10736
	private const float GoalFillBase = 0.15f;

	// Token: 0x040029F1 RID: 10737
	private const float MiniGameCountdown = 30f;

	// Token: 0x040029F2 RID: 10738
	private const float MinArrowRotation = 15f;

	// Token: 0x040029F3 RID: 10739
	private const float CountdownFill = 0.2f;

	// Token: 0x040029F4 RID: 10740
	private const float MaxRotationThreshold = 179.9f;

	// Token: 0x040029F5 RID: 10741
	private const float MinRotationThreshold = 0.1f;

	// Token: 0x040029F6 RID: 10742
	private const string TutorialBitName = "ic2";

	// Token: 0x040029F7 RID: 10743
	private const int TutorialBitIndex = 47;

	// Token: 0x040029F8 RID: 10744
	public UIButton buttonFish;

	// Token: 0x040029F9 RID: 10745
	public UILabel labelNodePower;

	// Token: 0x040029FA RID: 10746
	public UISprite spriteGoal;

	// Token: 0x040029FB RID: 10747
	public UISprite spriteFish;

	// Token: 0x040029FC RID: 10748
	public UISprite spriteTime;

	// Token: 0x040029FD RID: 10749
	public GameObject root;

	// Token: 0x040029FE RID: 10750
	public Transform goalPivot;

	// Token: 0x040029FF RID: 10751
	public Transform markerPivot;

	// Token: 0x04002A00 RID: 10752
	public Transform goalNearPivot;

	// Token: 0x04002A01 RID: 10753
	public Transform goalFarPivot;

	// Token: 0x04002A02 RID: 10754
	private Quaternion currentRotation;

	// Token: 0x04002A03 RID: 10755
	private Quaternion targetRotation;

	// Token: 0x04002A04 RID: 10756
	private Color normal;

	// Token: 0x04002A05 RID: 10757
	private Color highlight;

	// Token: 0x04002A06 RID: 10758
	private bool miniGameActive;

	// Token: 0x04002A07 RID: 10759
	private float countdown;

	// Token: 0x04002A08 RID: 10760
	private float elapsed;

	// Token: 0x04002A09 RID: 10761
	private float speed;

	// Token: 0x04002A0A RID: 10762
	private float time;

	// Token: 0x04002A0B RID: 10763
	private float goalAngleNear;

	// Token: 0x04002A0C RID: 10764
	private float goalAngleFar;

	// Token: 0x04002A0D RID: 10765
	private float markerAngle;

	// Token: 0x04002A0E RID: 10766
	private float snapMin;

	// Token: 0x04002A0F RID: 10767
	private float snapMax;

	// Token: 0x04002A10 RID: 10768
	private float snapRate;

	// Token: 0x04002A11 RID: 10769
	private float speedMin;

	// Token: 0x04002A12 RID: 10770
	private float speedMax;

	// Token: 0x04002A13 RID: 10771
	private float speedModifier;

	// Token: 0x04002A14 RID: 10772
	private float timeMin;

	// Token: 0x04002A15 RID: 10773
	private float timeMax;

	// Token: 0x04002A16 RID: 10774
	private ResourceMachine machine;

	// Token: 0x04002A17 RID: 10775
	private RarityType itemRarity;

	// Token: 0x04002A18 RID: 10776
	private RarityType rodRarity;
}
