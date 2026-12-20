using System;
using UnityEngine;

// Token: 0x02000632 RID: 1586
public class UIScoreboard : MonoBehaviour
{
	// Token: 0x060028B6 RID: 10422 RVA: 0x000EE668 File Offset: 0x000EC868
	protected virtual void Awake()
	{
		this.scoreBar.gameObject.SetActive(false);
		this.visible = false;
		Scoreboard.ScoreUpdated += this.OnScoreUpdated;
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x000EE693 File Offset: 0x000EC893
	protected virtual void OnDestroy()
	{
		Scoreboard.ScoreUpdated -= this.OnScoreUpdated;
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x000EE6A6 File Offset: 0x000EC8A6
	private void OnScoreUpdated()
	{
		this.scoreBar.UpdateScore();
	}

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x060028B9 RID: 10425 RVA: 0x000EE6B3 File Offset: 0x000EC8B3
	// (set) Token: 0x060028BA RID: 10426 RVA: 0x000EE6BC File Offset: 0x000EC8BC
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
				if (this.visible)
				{
					this.scoreBar.gameObject.SetActive(true);
					this.scoreBar.Init();
					this.grid.Reposition();
					this.OnScoreUpdated();
					this.portrait.bottomAnchor.Set(this.portrait.bottomAnchor.target, this.portrait.bottomAnchor.relative, (float)(this.portrait.bottomAnchor.absolute - 65));
					this.portrait.topAnchor.Set(this.portrait.topAnchor.target, this.portrait.topAnchor.relative, (float)(this.portrait.topAnchor.absolute - 65));
					return;
				}
				this.scoreBar.gameObject.SetActive(false);
				this.portrait.bottomAnchor.Set(this.portrait.bottomAnchor.target, this.portrait.bottomAnchor.relative, (float)(this.portrait.bottomAnchor.absolute + 65));
				this.portrait.topAnchor.Set(this.portrait.topAnchor.target, this.portrait.topAnchor.relative, (float)(this.portrait.topAnchor.absolute + 65));
			}
		}
	}

	// Token: 0x04002689 RID: 9865
	public ScoreBar scoreBar;

	// Token: 0x0400268A RID: 9866
	public UIGrid grid;

	// Token: 0x0400268B RID: 9867
	public UIWidget portrait;

	// Token: 0x0400268C RID: 9868
	private bool visible = true;
}
