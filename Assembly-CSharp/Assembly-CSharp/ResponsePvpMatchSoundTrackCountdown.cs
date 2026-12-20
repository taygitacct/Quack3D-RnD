using System;

// Token: 0x0200054D RID: 1357
internal class ResponsePvpMatchSoundTrackCountdown : Response
{
	// Token: 0x06002218 RID: 8728 RVA: 0x000CBCBD File Offset: 0x000C9EBD
	public ResponsePvpMatchSoundTrackCountdown()
	{
		this.type = 20;
		this.cmd = 11;
	}

	// Token: 0x06002219 RID: 8729 RVA: 0x000CBCD5 File Offset: 0x000C9ED5
	public ResponsePvpMatchSoundTrackCountdown(int soundTrackID)
	{
		this.type = 20;
		this.cmd = 11;
		this.soundTrackID = soundTrackID;
	}

	// Token: 0x04001F37 RID: 7991
	public int soundTrackID;
}
