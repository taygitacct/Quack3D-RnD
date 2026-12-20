using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000767 RID: 1895
public class UIPvPSiegeElement : MonoBehaviour
{
	// Token: 0x140000EC RID: 236
	// (add) Token: 0x06003706 RID: 14086 RVA: 0x00181718 File Offset: 0x0017F918
	// (remove) Token: 0x06003707 RID: 14087 RVA: 0x00181750 File Offset: 0x0017F950
	public event Action StateUpdated;

	// Token: 0x06003708 RID: 14088 RVA: 0x00181785 File Offset: 0x0017F985
	public void Init(UIPvPSiege mainUI)
	{
		this.siegeUI = mainUI;
	}

	// Token: 0x06003709 RID: 14089 RVA: 0x00181790 File Offset: 0x0017F990
	public void OnEnable()
	{
		this.previousState = 0;
		this.spawn.StateUpdated += this.OnSpawnStateUpdated;
		foreach (UIPvPSiegeElement uipvPSiegeElement in this.parents)
		{
			uipvPSiegeElement.spawn.StateUpdated += this.OnSpawnStateUpdated;
		}
		this.RefershSpawnState();
	}

	// Token: 0x0600370A RID: 14090 RVA: 0x00181818 File Offset: 0x0017FA18
	public void OnDisable()
	{
		this.spawn.StateUpdated -= this.OnSpawnStateUpdated;
		foreach (UIPvPSiegeElement uipvPSiegeElement in this.parents)
		{
			uipvPSiegeElement.spawn.StateUpdated -= this.OnSpawnStateUpdated;
		}
	}

	// Token: 0x0600370B RID: 14091 RVA: 0x00181890 File Offset: 0x0017FA90
	public void Update()
	{
	}

	// Token: 0x0600370C RID: 14092 RVA: 0x00181892 File Offset: 0x0017FA92
	private void OnSpawnStateUpdated(byte state)
	{
		this.RefershSpawnState();
	}

	// Token: 0x0600370D RID: 14093 RVA: 0x0018189C File Offset: 0x0017FA9C
	private void RefershSpawnState()
	{
		if (this.previousState != this.spawn.State)
		{
			this.Flash();
		}
		this.Sprite.width = (this.Sprite.height = 13);
		if (this.spawn.State == 0)
		{
			this.Sprite.color = this.InactiveColor;
			this.Highlight.gameObject.SetActive(false);
		}
		else
		{
			this.Sprite.color = this.ActiveColor;
			if (this.IsUnLocked)
			{
				this.Sprite.width = (this.Sprite.height = 14);
				this.Highlight.gameObject.SetActive(false);
			}
			else
			{
				this.Highlight.gameObject.SetActive(true);
			}
		}
		this.previousState = this.spawn.State;
		if (this.StateUpdated != null)
		{
			this.StateUpdated();
		}
	}

	// Token: 0x0600370E RID: 14094 RVA: 0x0018198A File Offset: 0x0017FB8A
	private void Flash()
	{
		if (this.flashRoutine != null)
		{
			base.StopCoroutine(this.flashRoutine);
		}
		this.flashRoutine = base.StartCoroutine(this.FlashRoutine());
	}

	// Token: 0x0600370F RID: 14095 RVA: 0x001819B2 File Offset: 0x0017FBB2
	private IEnumerator FlashRoutine()
	{
		float duration = this.siegeUI.flashDuration;
		UISprite backgroundSprite = this.siegeUI.spriteBackground.GetComponent<UISprite>();
		float t = 0f;
		int num;
		for (int i = 0; i < this.siegeUI.numberFlashes; i = num + 1)
		{
			while (t < duration)
			{
				t += Time.deltaTime;
				backgroundSprite.color = Color.Lerp(this.siegeUI.flashColor, this.siegeUI.baseColor, t / duration);
				yield return null;
			}
			t = 0f;
			while (t < duration)
			{
				t += Time.deltaTime;
				backgroundSprite.color = Color.Lerp(this.siegeUI.baseColor, this.siegeUI.flashColor, t / duration);
				yield return null;
			}
			num = i;
		}
		this.flashRoutine = null;
		yield break;
	}

	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x06003710 RID: 14096 RVA: 0x001819C4 File Offset: 0x0017FBC4
	public bool IsUnLocked
	{
		get
		{
			if (this.parents.Count == 0)
			{
				return true;
			}
			using (List<UIPvPSiegeElement>.Enumerator enumerator = this.parents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.spawn.State == 0)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x040034EB RID: 13547
	public Color ActiveColor;

	// Token: 0x040034EC RID: 13548
	public Color InactiveColor;

	// Token: 0x040034ED RID: 13549
	public List<UIPvPSiegeElement> parents;

	// Token: 0x040034EE RID: 13550
	public NPCSpawn spawn;

	// Token: 0x040034EF RID: 13551
	public UISprite Sprite;

	// Token: 0x040034F0 RID: 13552
	public UISprite Highlight;

	// Token: 0x040034F1 RID: 13553
	public byte previousState;

	// Token: 0x040034F3 RID: 13555
	private Coroutine flashRoutine;

	// Token: 0x040034F4 RID: 13556
	private UIPvPSiege siegeUI;
}
