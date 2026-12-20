using System;

// Token: 0x020002ED RID: 749
public class DuelResult
{
	// Token: 0x060016A5 RID: 5797 RVA: 0x0008D1B6 File Offset: 0x0008B3B6
	public DuelResult(bool isWinner)
	{
		this.isWinner = isWinner;
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x0008D1C8 File Offset: 0x0008B3C8
	public void Show()
	{
		DuelEnd.Show(this.isWinner);
		Player me = Entities.Instance.me;
		Player playerById = Entities.Instance.GetPlayerById(me.DuelOpponentID);
		if (playerById != null)
		{
			playerById.DuelOpponentID = -1;
			playerById.RefreshReaction();
		}
		me.DuelOpponentID = -1;
		me.CheckPvpState();
		Session.MyPlayerData.duelResult = null;
	}

	// Token: 0x0400113C RID: 4412
	private bool isWinner;
}
