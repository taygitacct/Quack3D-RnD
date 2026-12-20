using System;
using System.Collections.Generic;

// Token: 0x020003DB RID: 987
public class ComEmoteData
{
	// Token: 0x04001941 RID: 6465
	public Dictionary<int, Emote> Emotes = new Dictionary<int, Emote>();

	// Token: 0x04001942 RID: 6466
	public Dictionary<int, EmoteCategory> EmoteCategories = new Dictionary<int, EmoteCategory>();

	// Token: 0x04001943 RID: 6467
	public Dictionary<int, EmotePropType> EmotePropTypes = new Dictionary<int, EmotePropType>();

	// Token: 0x04001944 RID: 6468
	public Dictionary<int, EmoteSFXLocation> EmoteSFXLocations = new Dictionary<int, EmoteSFXLocation>();

	// Token: 0x04001945 RID: 6469
	public Dictionary<int, EmoteSheatheState> EmoteSheatheStates = new Dictionary<int, EmoteSheatheState>();
}
