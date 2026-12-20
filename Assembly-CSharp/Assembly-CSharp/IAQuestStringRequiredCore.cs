using System;

// Token: 0x02000088 RID: 136
public class IAQuestStringRequiredCore : IARequiredCore
{
	// Token: 0x060002DA RID: 730 RVA: 0x00011618 File Offset: 0x0000F818
	public IAQuestStringRequiredCore()
	{
		Session.MyPlayerData.QuestStringUpdated += this.OnQuestStringUpdated;
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00011638 File Offset: 0x0000F838
	~IAQuestStringRequiredCore()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestStringUpdated -= this.OnQuestStringUpdated;
		}
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0001167C File Offset: 0x0000F87C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		switch (this.Comparison)
		{
		case ComparisonType.GreaterThanOrEqual:
			return myPlayerData.GetQSValue(this.QSIndex) >= this.QSValue;
		case ComparisonType.GreaterThan:
			return myPlayerData.GetQSValue(this.QSIndex) > this.QSValue;
		case ComparisonType.Equal:
			return myPlayerData.GetQSValue(this.QSIndex) == this.QSValue;
		case ComparisonType.LessThan:
			return myPlayerData.GetQSValue(this.QSIndex) < this.QSValue;
		case ComparisonType.LessThanOrEqual:
			return myPlayerData.GetQSValue(this.QSIndex) <= this.QSValue;
		case ComparisonType.NotEqual:
			return myPlayerData.GetQSValue(this.QSIndex) != this.QSValue;
		default:
			return false;
		}
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0001173B File Offset: 0x0000F93B
	private void OnQuestStringUpdated(int index, int value)
	{
		if (this.QSIndex == index)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0400024B RID: 587
	public int QSIndex;

	// Token: 0x0400024C RID: 588
	public int QSValue;

	// Token: 0x0400024D RID: 589
	public ComparisonType Comparison;
}
