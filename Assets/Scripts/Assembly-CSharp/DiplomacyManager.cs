using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Timber_and_Stone;
using Timber_and_Stone.API;

// Relations between the two player settlements: neutral (default — settlers do
// not fight but do not interact or share vision), ally (shared vision, doors),
// enemy (attack each other). Ceasefire moves a relation back to neutral.
// Trade offers exchange resources between the two storages.
// The host is authoritative; the client mirrors state from snapshot meta/events.
public static class DiplomacyManager
{
	public enum Rel
	{
		Neutral,
		Ally,
		Enemy
	}

	public static string[] Names = new string[2] { "Host", "Player" };

	private static Rel[,] relations = new Rel[2, 2];

	public static List<Proposal> proposals = new List<Proposal>();

	public class Proposal
	{
		public int from;

		public int to;

		public string kind; // ally | ceasefire | trade

		public int[] giveRes;

		public int[] giveQty;

		public int[] wantRes;

		public int[] wantQty;
	}

	public static Rel GetRel(int a, int b)
	{
		if (a == b)
		{
			return Rel.Ally;
		}
		return relations[a, b];
	}

	public static void SetRel(int a, int b, Rel rel)
	{
		relations[a, b] = rel;
		relations[b, a] = rel;
	}

	public static void Reset()
	{
		relations = new Rel[2, 2];
		proposals = new List<Proposal>();
	}

	// Host-side application of a diplomacy command coming from `from` slot.
	public static void ApplyCommand(NetCommand cmd, int from)
	{
		int to = cmd.to;
		if (to < 0 || to > 1 || to == from)
		{
			return;
		}
		switch (cmd.a)
		{
		case "ally":
		case "ceasefire":
		case "trade":
		{
			Proposal proposal = new Proposal
			{
				from = from,
				to = to,
				kind = cmd.a
			};
			if (cmd.give != null)
			{
				proposal.giveRes = new int[cmd.give.Length];
				proposal.giveQty = new int[cmd.give.Length];
				for (int i = 0; i < cmd.give.Length; i++)
				{
					proposal.giveRes[i] = cmd.give[i][0];
					proposal.giveQty[i] = cmd.give[i][1];
				}
			}
			if (cmd.want != null)
			{
				proposal.wantRes = new int[cmd.want.Length];
				proposal.wantQty = new int[cmd.want.Length];
				for (int i = 0; i < cmd.want.Length; i++)
				{
					proposal.wantRes[i] = cmd.want[i][0];
					proposal.wantQty[i] = cmd.want[i][1];
				}
			}
			// replace an older proposal from the same player to the same target
			proposals.RemoveAll((Proposal p) => p.from == from && p.to == to && p.kind == cmd.a);
			proposals.Add(proposal);
			break;
		}
		case "war":
			SetRel(from, to, Rel.Enemy);
			proposals.RemoveAll((Proposal p) => p.from == from && p.to == to);
			break;
		case "accept":
		case "decline":
		{
			// the responder (other slot) answers a proposal addressed to them
			Proposal match = null;
			foreach (Proposal proposal2 in proposals)
			{
				if (proposal2.to == from && proposal2.kind != "trade")
				{
					match = proposal2;
					break;
				}
			}
			foreach (Proposal proposal3 in proposals)
			{
				if (proposal3.to == from && proposal3.kind == "trade")
				{
					match = proposal3;
					break;
				}
			}
			if (match == null)
			{
				return;
			}
			if (cmd.a == "accept")
			{
				if (match.kind == "ally")
				{
					SetRel(match.from, match.to, Rel.Ally);
				}
				else if (match.kind == "ceasefire")
				{
					SetRel(match.from, match.to, Rel.Neutral);
				}
				else if (match.kind == "trade")
				{
					ExecuteTrade(match);
				}
			}
			proposals.Remove(match);
			break;
		}
		}
	}

	private static void ExecuteTrade(Proposal proposal)
	{
		NetManager net = NetManager.Active;
		IStorage fromStorage = net.SlotFaction(proposal.from)?.storage;
		IStorage toStorage = net.SlotFaction(proposal.to)?.storage;
		if (fromStorage == null || toStorage == null)
		{
			return;
		}
		bool ok = true;
		if (proposal.giveRes != null)
		{
			for (int i = 0; i < proposal.giveRes.Length; i++)
			{
				if (fromStorage.getResource(Resource.FromID(proposal.giveRes[i])) < proposal.giveQty[i])
				{
					ok = false;
				}
			}
		}
		if (proposal.wantRes != null)
		{
			for (int i = 0; i < proposal.wantRes.Length; i++)
			{
				if (toStorage.getResource(Resource.FromID(proposal.wantRes[i])) < proposal.wantQty[i])
				{
					ok = false;
				}
			}
		}
		if (!ok)
		{
			return;
		}
		if (proposal.giveRes != null)
		{
			for (int i = 0; i < proposal.giveRes.Length; i++)
			{
				fromStorage.setResource(Resource.FromID(proposal.giveRes[i]), fromStorage.getResource(Resource.FromID(proposal.giveRes[i])) - proposal.giveQty[i]);
				toStorage.addResource(Resource.FromID(proposal.giveRes[i]), proposal.giveQty[i]);
			}
		}
		if (proposal.wantRes != null)
		{
			for (int i = 0; i < proposal.wantRes.Length; i++)
			{
				toStorage.setResource(Resource.FromID(proposal.wantRes[i]), toStorage.getResource(Resource.FromID(proposal.wantRes[i])) - proposal.wantQty[i]);
				fromStorage.addResource(Resource.FromID(proposal.wantRes[i]), proposal.wantQty[i]);
			}
		}
	}

	// ---------- serialisation (snapshot meta + save section) ----------

	public static string DumpRelations()
	{
		return GetRel(0, 1).ToString();
	}

	public static void LoadRelations(string text)
	{
		if (Enum.TryParse(text, out Rel rel))
		{
			SetRel(0, 1, rel);
		}
	}

	public static string DumpProposals()
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < proposals.Count; i++)
		{
			Proposal proposal = proposals[i];
			if (i > 0)
			{
				sb.Append(';');
			}
			sb.Append(proposal.from).Append(',').Append(proposal.to).Append(',').Append(proposal.kind);
			AppendPairs(sb, proposal.giveRes, proposal.giveQty);
			AppendPairs(sb, proposal.wantRes, proposal.wantQty);
		}
		return sb.ToString();
	}

	private static void AppendPairs(StringBuilder sb, int[] res, int[] qty)
	{
		sb.Append('|');
		if (res != null)
		{
			for (int i = 0; i < res.Length; i++)
			{
				if (i > 0)
				{
					sb.Append(',');
				}
				sb.Append(res[i]).Append(':').Append(qty[i]);
			}
		}
	}

	public static void LoadProposals(string text)
	{
		proposals = new List<Proposal>();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (string entry in text.Split(';'))
		{
			string[] head = entry.Split(',');
			if (head.Length < 3)
			{
				continue;
			}
			Proposal proposal = new Proposal
			{
				from = int.Parse(head[0]),
				to = int.Parse(head[1]),
				kind = head[2]
			};
			string[] tail = entry.Split('|');
			if (tail.Length > 1)
			{
				ReadPairs(tail[1], out proposal.giveRes, out proposal.giveQty);
			}
			if (tail.Length > 2)
			{
				ReadPairs(tail[2], out proposal.wantRes, out proposal.wantQty);
			}
			proposals.Add(proposal);
		}
	}

	private static void ReadPairs(string text, out int[] res, out int[] qty)
	{
		res = null;
		qty = null;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] pairs = text.Split(',');
		res = new int[pairs.Length];
		qty = new int[pairs.Length];
		for (int i = 0; i < pairs.Length; i++)
		{
			string[] pair = pairs[i].Split(':');
			res[i] = int.Parse(pair[0]);
			qty[i] = int.Parse(pair[1]);
		}
	}

	// ---------- save section ----------

	public class SaveSection : ISaveSection
	{
		public float priority => -80f;

		public void Save(Stream stream, out ushort version)
		{
			version = 1;
			StringBuilder sb = new StringBuilder();
			sb.Append("rel=").Append(DumpRelations()).Append('\n');
			sb.Append("names=").Append(Names[0]).Append('/').Append(Names[1]).Append('\n');
			sb.Append("proposals=").Append(DumpProposals()).Append('\n');
			stream.WriteBytes(Encoding.UTF8.GetBytes(sb.ToString()));
		}

		public void Load(Stream stream, ushort version)
		{
			if (stream == null)
			{
				return;
			}
			StringBuilder sb = new StringBuilder();
			byte[] buffer = new byte[256];
			int count;
			while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
			{
				sb.Append(Encoding.UTF8.GetString(buffer, 0, count));
			}
			foreach (string line in sb.ToString().Split('\n'))
			{
				string[] pair = line.Split(new char[1] { '=' }, 2);
				if (pair.Length != 2)
				{
					continue;
				}
				if (pair[0] == "rel")
				{
					LoadRelations(pair[1]);
				}
				else if (pair[0] == "names")
				{
					string[] names = pair[1].Split('/');
					if (names.Length == 2)
					{
						Names[0] = names[0];
						Names[1] = names[1];
					}
				}
				else if (pair[0] == "proposals")
				{
					LoadProposals(pair[1]);
				}
			}
		}
	}
}