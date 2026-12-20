using System;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000820 RID: 2080
	public enum DialogueCameraLayers
	{
		// Token: 0x0400384E RID: 14414
		Default = -1,
		// Token: 0x0400384F RID: 14415
		DialogueCharacters,
		// Token: 0x04003850 RID: 14416
		DialogueCharactersAndMe,
		// Token: 0x04003851 RID: 14417
		NoCharacters,
		// Token: 0x04003852 RID: 14418
		PlayersAndDialogue,
		// Token: 0x04003853 RID: 14419
		Everyone,
		// Token: 0x04003854 RID: 14420
		EveryoneButMe,
		// Token: 0x04003855 RID: 14421
		EveryoneButOtherPlayers,
		// Token: 0x04003856 RID: 14422
		MapCharactersOnly,
		// Token: 0x04003857 RID: 14423
		EveryoneButCopies
	}
}
