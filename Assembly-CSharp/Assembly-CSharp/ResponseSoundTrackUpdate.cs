using System;

// Token: 0x02000563 RID: 1379
internal class ResponseSoundTrackUpdate : Response
{
	// Token: 0x06002230 RID: 8752 RVA: 0x000CBEDF File Offset: 0x000CA0DF
	public ResponseSoundTrackUpdate()
	{
		this.type = 8;
		this.cmd = 6;
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x000CBEF5 File Offset: 0x000CA0F5
	public ResponseSoundTrackUpdate(int soundTrackID)
	{
		this.type = 8;
		this.cmd = 6;
		this.soundTrackID = soundTrackID;
	}

	// Token: 0x04001F6F RID: 8047
	public int soundTrackID;
}
