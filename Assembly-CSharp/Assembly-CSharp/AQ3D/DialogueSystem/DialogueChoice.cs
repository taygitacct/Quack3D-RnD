using System;
using System.Collections.Generic;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000823 RID: 2083
	[Serializable]
	public class DialogueChoice
	{
		// Token: 0x0600393F RID: 14655 RVA: 0x00188808 File Offset: 0x00186A08
		public bool IsAvailable(string owner)
		{
			if (string.IsNullOrWhiteSpace(this.Requirements))
			{
				return true;
			}
			if (this.parsedRequirements == null)
			{
				this.parsedRequirements = ApopMap.ParseRequirements(this.Requirements, owner);
			}
			using (List<IARequiredCore>.Enumerator enumerator = this.parsedRequirements.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsRequirementMet(Session.MyPlayerData))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x04003886 RID: 14470
		public string Text;

		// Token: 0x04003887 RID: 14471
		public int NextFrameID;

		// Token: 0x04003888 RID: 14472
		public string Action;

		// Token: 0x04003889 RID: 14473
		public bool SkipCompleteAction;

		// Token: 0x0400388A RID: 14474
		public string Requirements;

		// Token: 0x0400388B RID: 14475
		public bool ShowWhenLocked;

		// Token: 0x0400388C RID: 14476
		public string LockedText;

		// Token: 0x0400388D RID: 14477
		[NonSerialized]
		private List<IARequiredCore> parsedRequirements;
	}
}
