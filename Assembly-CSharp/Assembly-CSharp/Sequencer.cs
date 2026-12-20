using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200033F RID: 831
public class Sequencer
{
	// Token: 0x06001C56 RID: 7254 RVA: 0x000B0D4D File Offset: 0x000AEF4D
	public Sequencer()
	{
		this.events = new LinkedList<SequencedEvent>();
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x000B0D60 File Offset: 0x000AEF60
	public void Add(SequencedEvent e)
	{
		if (this.events.Count == 0)
		{
			this.events.AddLast(e);
			return;
		}
		for (LinkedListNode<SequencedEvent> linkedListNode = this.events.First; linkedListNode != this.events.Last; linkedListNode = linkedListNode.Next)
		{
			SequencedEvent value = linkedListNode.Value;
			if (e.time < value.time)
			{
				this.events.AddBefore(linkedListNode, e);
				return;
			}
		}
		this.events.AddLast(e);
	}

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x06001C58 RID: 7256 RVA: 0x000B0DDC File Offset: 0x000AEFDC
	public int Count
	{
		get
		{
			return this.events.Count;
		}
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x000B0DEC File Offset: 0x000AEFEC
	public LinkedList<SequencedEvent> GetCurrentEvents()
	{
		float time = Time.time;
		LinkedList<SequencedEvent> linkedList = new LinkedList<SequencedEvent>();
		while (this.events.Count > 0 && this.events.First.Value.time <= time)
		{
			linkedList.AddLast(this.events.First.Value);
			this.events.RemoveFirst();
		}
		return linkedList;
	}

	// Token: 0x04001585 RID: 5509
	private LinkedList<SequencedEvent> events;
}
