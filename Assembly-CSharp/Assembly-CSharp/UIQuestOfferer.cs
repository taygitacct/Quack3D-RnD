using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006C9 RID: 1737
public class UIQuestOfferer : MonoBehaviour
{
	// Token: 0x06003255 RID: 12885 RVA: 0x00162E0A File Offset: 0x0016100A
	private void Start()
	{
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x00162E0C File Offset: 0x0016100C
	public void Init()
	{
		this.Visible = false;
		this.UpdateOfferer();
	}

	// Token: 0x06003257 RID: 12887 RVA: 0x00162E1B File Offset: 0x0016101B
	public void OnEnable()
	{
		this.available = Session.MyPlayerData.AvailableQuest;
		Entities.Instance.me.LevelUpdated += this.OnLevelUpdated;
	}

	// Token: 0x06003258 RID: 12888 RVA: 0x00162E48 File Offset: 0x00161048
	private void OnLevelUpdated()
	{
		this.UpdateOfferer();
	}

	// Token: 0x06003259 RID: 12889 RVA: 0x00162E50 File Offset: 0x00161050
	public void OnDisable()
	{
		this.available = null;
		Entities.Instance.me.LevelUpdated -= this.OnLevelUpdated;
	}

	// Token: 0x170004EB RID: 1259
	// (get) Token: 0x0600325A RID: 12890 RVA: 0x00162E74 File Offset: 0x00161074
	// (set) Token: 0x0600325B RID: 12891 RVA: 0x00162E7C File Offset: 0x0016107C
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
				this.OpenCloseButton.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x00162EB5 File Offset: 0x001610B5
	public void ShowQuest(Quest quest)
	{
		if (this.available != quest)
		{
			this.available = quest;
			if (this.available == null)
			{
				this.Visible = false;
				return;
			}
			this.Visible = true;
			this.UpdateOfferer();
		}
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x00162EE4 File Offset: 0x001610E4
	private void UpdateOfferer()
	{
		if (this.available == null)
		{
			return;
		}
		this.LabelQuestName.text = this.available.Name;
		if (Session.MyPlayerData.HasQuest(this.available.ID))
		{
			this.LabelQuestAvailable.text = "Continue Quest...";
			this.SpriteScrollIcon.gameObject.SetActive(true);
			this.LabelQuestScroll.gameObject.SetActive(false);
			this.SpriteLockedIcon.gameObject.SetActive(false);
			return;
		}
		if (Session.MyPlayerData.IsQuestAcceptable(this.available))
		{
			this.LabelQuestAvailable.text = "Quest Available";
			this.SpriteScrollIcon.gameObject.SetActive(true);
			this.LabelQuestScroll.gameObject.SetActive(true);
			this.SpriteLockedIcon.gameObject.SetActive(false);
			return;
		}
		this.LabelQuestAvailable.text = "Quest (Level " + this.available.RequiredLevel.ToString() + ")";
		this.SpriteScrollIcon.gameObject.SetActive(false);
		this.SpriteLockedIcon.gameObject.SetActive(true);
	}

	// Token: 0x0600325E RID: 12894 RVA: 0x00163010 File Offset: 0x00161210
	public void OnClick()
	{
		UIQuest.ShowLog(this.available);
	}

	// Token: 0x0600325F RID: 12895 RVA: 0x0016301D File Offset: 0x0016121D
	public void OnToggleTab()
	{
		base.StartCoroutine(this.ToggleTab());
	}

	// Token: 0x06003260 RID: 12896 RVA: 0x0016302C File Offset: 0x0016122C
	private IEnumerator ToggleTab()
	{
		if (!this.isMinimized)
		{
			this.SpriteDivider.gameObject.SetActive(false);
			this.LabelQuestAvailable.gameObject.SetActive(false);
			this.LabelQuestName.gameObject.SetActive(false);
		}
		this.OpenCloseButton.isEnabled = false;
		this.SpriteContainerButton.isEnabled = false;
		this.SpriteScrollIcon.updateAnchors = UIRect.AnchorUpdate.OnUpdate;
		this.SpriteLockedIcon.updateAnchors = UIRect.AnchorUpdate.OnUpdate;
		int startWidth = this.isMinimized ? 105 : 330;
		int endWidth = this.isMinimized ? 330 : 105;
		float startRotation = (float)(this.isMinimized ? 180 : 0);
		float endRotation = (float)(this.isMinimized ? 0 : 180);
		float time = 0.2f;
		float timeElapsed = 0f;
		Quaternion rotation;
		while (timeElapsed < time)
		{
			timeElapsed += Time.deltaTime;
			float num = timeElapsed / time;
			num = Mathf.Cos((num + 1f) * 3.1415927f) / 2f + 0.5f;
			this.SpriteContainer.width = (int)Mathf.LerpUnclamped((float)startWidth, (float)endWidth, num);
			float z = Mathf.LerpUnclamped(startRotation, endRotation, num);
			rotation = Quaternion.Euler(0f, 0f, z);
			this.OpenCloseButton.transform.rotation = rotation;
			yield return new WaitForEndOfFrame();
		}
		this.OpenCloseButton.isEnabled = true;
		this.SpriteContainerButton.isEnabled = true;
		this.SpriteContainer.width = endWidth;
		rotation = Quaternion.Euler(0f, 0f, endRotation);
		this.OpenCloseButton.transform.rotation = rotation;
		this.SpriteScrollIcon.updateAnchors = UIRect.AnchorUpdate.OnEnable;
		this.SpriteScrollIcon.UpdateAnchors();
		this.SpriteLockedIcon.updateAnchors = UIRect.AnchorUpdate.OnEnable;
		this.SpriteLockedIcon.UpdateAnchors();
		if (this.isMinimized)
		{
			this.SpriteDivider.gameObject.SetActive(true);
			this.LabelQuestAvailable.gameObject.SetActive(true);
			this.LabelQuestName.gameObject.SetActive(true);
		}
		this.isMinimized = !this.isMinimized;
		yield break;
	}

	// Token: 0x04003062 RID: 12386
	public UILabel LabelQuestAvailable;

	// Token: 0x04003063 RID: 12387
	public UILabel LabelQuestName;

	// Token: 0x04003064 RID: 12388
	public UISprite SpriteDivider;

	// Token: 0x04003065 RID: 12389
	public UISprite SpriteContainer;

	// Token: 0x04003066 RID: 12390
	public UISprite SpriteOpenClose;

	// Token: 0x04003067 RID: 12391
	public UISprite SpriteScrollIcon;

	// Token: 0x04003068 RID: 12392
	public UILabel LabelQuestScroll;

	// Token: 0x04003069 RID: 12393
	public UISprite SpriteLockedIcon;

	// Token: 0x0400306A RID: 12394
	public UIButton OpenCloseButton;

	// Token: 0x0400306B RID: 12395
	public UIButton SpriteContainerButton;

	// Token: 0x0400306C RID: 12396
	private Quest available;

	// Token: 0x0400306D RID: 12397
	private bool isMinimized;

	// Token: 0x0400306E RID: 12398
	private bool visible = true;
}
