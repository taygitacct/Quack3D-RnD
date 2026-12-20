using System;
using System.Collections.Generic;

// Token: 0x02000515 RID: 1301
public class ResponseMachineListenerUpdate : Response
{
	// Token: 0x060021CD RID: 8653 RVA: 0x000CB54F File Offset: 0x000C974F
	public ResponseMachineListenerUpdate()
	{
		this.type = 19;
		this.cmd = 16;
	}

	// Token: 0x060021CE RID: 8654 RVA: 0x000CB567 File Offset: 0x000C9767
	public ResponseMachineListenerUpdate(List<ComMachineListener> listeners)
	{
		this.type = 19;
		this.cmd = 16;
		this.listeners = listeners;
	}

	// Token: 0x04001EAB RID: 7851
	public List<ComMachineListener> listeners;
}
