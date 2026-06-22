using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace SettlementSelfBuild.SettlementData;

public class SikaSettlementData
{
	[SaveableField(1)]
	public int NewSettlementId = 0;

	[SaveableField(2)]
	public List<string> SettlementSpecs = new List<string>();

	[SaveableField(3)]
	public Dictionary<string, string> SettlementTemplateMapping = new Dictionary<string, string>();

	[SaveableField(4)]
	public Dictionary<string, Vec2> SettlementTemplateMapping2 = new Dictionary<string, Vec2>();
}
