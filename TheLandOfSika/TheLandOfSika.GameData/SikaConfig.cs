using Newtonsoft.Json;

namespace TheLandOfSika.GameData;

public class SikaConfig
{
	public static SikaConfig sikaConfig = new SikaConfig();

	public bool isCharactersLoaded = false;

	public bool isItemsLoaded = false;

	[JsonProperty("customItemId")]
	public string[] CustomItemId { get; set; }
}
