using System;

// Token: 0x020000F2 RID: 242
public interface ITimedListener
{
	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060003FD RID: 1021
	float LastServerTimestamp { get; }

	// Token: 0x060003FE RID: 1022
	void Init();

	// Token: 0x060003FF RID: 1023
	void SyncToServer(bool last);
}
