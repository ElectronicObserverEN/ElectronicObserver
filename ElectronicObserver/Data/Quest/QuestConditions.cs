using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ElectronicObserver.Core.Types;

namespace ElectronicObserver.Data.Quest;

public static class QuestConditions
{
	/// <summary>
	/// Returns <see langword="true"/> if the fleet matches the quest's condition, <see langword="false"/> if it does not, and <see langword="null"/> if the quest does not have a condition.
	/// </summary>
	public static bool? MatchesCondition(int questId, FleetData fleet)
	{
		ReadOnlyCollection<IShipData?>? members = fleet.MembersWithoutEscaped;

		if (members == null) return false;

		ShipTypes empty = (ShipTypes)(-1);
		List<ShipTypes> memberstype = [.. members.Select(s => s?.MasterShip?.ShipType ?? empty)];

		switch (questId)
		{
			// |249|月|「第五戦隊」出撃せよ！|2-5ボスS勝利1|要「那智」「妙高」「羽黒」
			case 249:
			{
				bool nachi = false, myoukou = false, haguro = false;
				foreach (var ship in members)
				{
					switch (ship?.MasterShip?.NameReading)
					{
						case "なち":
							nachi = true;
							break;
						case "みょうこう":
							myoukou = true;
							break;
						case "はぐろ":
							haguro = true;
							break;
					}
				}
				return nachi && myoukou && haguro;
			}

			// |257|月|「水雷戦隊」南西へ！|1-4ボスS勝利1|要軽巡旗艦、軽巡3隻まで、他駆逐艦　他艦種禁止
			case 257:
				return
					memberstype[0] == ShipTypes.LightCruiser &&
					memberstype.Count(t => t == ShipTypes.LightCruiser) <= 3 &&
					memberstype.All(t => t == ShipTypes.Destroyer || t == ShipTypes.LightCruiser || t == empty);

			// |259|月|「水上打撃部隊」南方へ！|5-1ボスS勝利1|要(大和型or長門型or伊勢型or扶桑型)3/軽巡1　巡戦禁止、戦艦追加禁止
			case 259:
			{
				int battleships = 0;
				bool hasLightCruiser = false;
				foreach (var ship in members)
				{
					switch (ship?.MasterShip?.ShipType)
					{
						case ShipTypes.Battleship:
						case ShipTypes.Battlecruiser:
						case ShipTypes.AviationBattleship:
							switch (ship?.MasterShip?.ShipClass)
							{
								case 2:     // 伊勢型
								case 19:    // 長門型
								case 26:    // 扶桑型
								case 37:    // 大和型
									battleships++;
									break;
								default:
									battleships = -9999;
									break;
							}
							break;

						case ShipTypes.LightCruiser:
							hasLightCruiser = true;
							break;
					}
				}
				return battleships == 3 && hasLightCruiser;
			}

			// |264|月|「空母機動部隊」西へ！|4-2ボスS勝利1|要(空母or軽母or装母)2/駆逐2
			case 264:
				return
					memberstype.Count(t => t == ShipTypes.AircraftCarrier || t == ShipTypes.LightAircraftCarrier || t == ShipTypes.ArmoredAircraftCarrier) >= 2 &&
					memberstype.Count(t => t == ShipTypes.Destroyer) >= 2;

			// |266|月|「水上反撃部隊」突入せよ！|2-5ボスS勝利1|要駆逐旗艦、重巡1軽巡1駆逐4
			case 266:
				return
					memberstype[0] == ShipTypes.Destroyer &&
					memberstype.Count(t => t == ShipTypes.HeavyCruiser) == 1 &&
					memberstype.Count(t => t == ShipTypes.LightCruiser) == 1 &&
					memberstype.Count(t => t == ShipTypes.Destroyer) == 4;

			// |280|月|兵站線確保！海上警備を強化実施せよ！|1-2・1-3・1-4・2-1ボスS勝利各1|要(軽母or軽巡or雷巡or練巡)1/(駆逐or海防)3
			// |284|季|南西諸島方面「海上警備行動」発令！|1-4・2-1・2-2・2-3ボスS勝利各1|要(軽母or軽巡or雷巡or練巡)1/(駆逐or海防)3
			case 280:
			case 284:
				return
					memberstype.Any(t => t == ShipTypes.LightAircraftCarrier || t == ShipTypes.LightCruiser || t == ShipTypes.TorpedoCruiser || t == ShipTypes.TrainingCruiser) &&
					memberstype.Count(t => t == ShipTypes.Destroyer || t == ShipTypes.Escort) >= 3;

			// |854|季|戦果拡張任務！「Z作戦」前段作戦|2-4・6-1・6-3ボスA勝利各1/6-4ボスS勝利1|要第一艦隊
			case 854: return fleet.FleetID == 1;

			// |861|季|強行輸送艦隊、抜錨！|1-6終点到達2|要(航空戦艦or補給艦)2
			case 861:
				return
					memberstype.Count(t => t == ShipTypes.AviationBattleship || t == ShipTypes.FleetOiler) >= 2;

			// |862|季|前線の航空偵察を実施せよ！|6-3ボスA勝利2|要水母1軽巡2
			case 862:
				return
					memberstype.Count(t => t == ShipTypes.SeaplaneTender) >= 1 &&
					memberstype.Count(t => t == ShipTypes.LightCruiser) >= 2;

			// |873|季|北方海域警備を実施せよ！|3-1・3-2・3-3ボスA勝利各1|要軽巡1, 1エリア達成で50%,2エリアで80%
			case 873: return memberstype.Any(t => t == ShipTypes.LightCruiser);

			// |888|季|新編成「三川艦隊」、鉄底海峡に突入せよ！|5-1・5-3・5-4ボスS勝利各1|要(鳥海or青葉or衣笠or加古or古鷹or天龍or夕張)4
			case 888:
				return
					members.Count(s =>
					{
						switch (s?.MasterShip?.NameReading)
						{
							case "ちょうかい":
							case "あおば":
							case "きぬがさ":
							case "かこ":
							case "ふるたか":
							case "てんりゅう":
							case "ゆうばり":
								return true;
							default:
								return false;
						}
					}) >= 4;

			// |894|季|空母戦力の投入による兵站線戦闘哨戒|1-3・1-4・2-1・2-2・2-3ボスS勝利各1?|要空母系
			case 894:
				return
					memberstype.Any(t => t == ShipTypes.LightAircraftCarrier || t == ShipTypes.AircraftCarrier || t == ShipTypes.ArmoredAircraftCarrier);

			case 905: // By2
			{
				List<IShipData> ships = members.Where(s => s != null).ToList()!;

				bool escorts = ships.Count(s => s.MasterShip.ShipType == ShipTypes.Escort) >= 3;
				bool memberCount = ships.Count <= 5;

				return escorts && memberCount;
			}

			case 912: // By4
			{
				bool akashi = members[0].MasterShip.ShipId switch
				{
					ShipId.Akashi => true,
					ShipId.AkashiKai => true,
					_ => false
				};
				bool destroyers = members.Count(s => s?.MasterShip.ShipType == ShipTypes.Destroyer) >= 3;

				return akashi && destroyers;
			}

			// B140
			case 901:
				return
					members[0].ShipID == (int)ShipId.YuubariKaiNi ||
					members[0].ShipID == (int)ShipId.YuubariKaiNiToku ||
					members[0].ShipID == (int)ShipId.YuubariKaiNiD;

			// B141
			case 902:
			{
				bool melonFlag =
					members[0].ShipID == (int)ShipId.YuubariKaiNi ||
					members[0].ShipID == (int)ShipId.YuubariKaiNiToku ||
					members[0].ShipID == (int)ShipId.YuubariKaiNiD;

				bool mutsukis =
					members.Where(s => s?.MasterShip?.BaseShip() != null)
						.Count(s =>
							s.MasterShip.BaseShip().ShipID == (int)ShipId.Mutsuki ||
							s.MasterShip.BaseShip().ShipID == (int)ShipId.Kisaragi ||
							s.MasterShip.BaseShip().ShipID == (int)ShipId.Kikuzuki ||
							s.MasterShip.BaseShip().ShipID == (int)ShipId.Mochizuki ||
							s.MasterShip.BaseShip().ShipID == (int)ShipId.Uzuki ||
							s.MasterShip.BaseShip().ShipID == (int)ShipId.Yayoi) >= 3;

				return melonFlag && mutsukis;
			}

			case 883: // 7thAnvLB2
			{
				bool cl = HasShipType(members, 1, ShipTypes.LightCruiser);
				bool dd = HasShipType(members, 2, ShipTypes.Destroyer);

				return cl && dd;
			}

			case 910: // 7thAnvLB3
			{
				return true;
			}

			case 235: // B135
			{
				bool cl = HasShipType(members, 1, ShipTypes.LightCruiser);
				bool escorts = HasShipType(members, 3, ShipTypes.Destroyer, ShipTypes.Escort);

				return cl && escorts;
			}

			case 246: // WB02
			{
				return members[0]?.Level >= 100;
			}

			case 251: // B26
			{
				bool souryuuFlag = HasFlagship(members, ShipId.Souryuu, RemodelTier.KaiNi);
				bool hiryuu = HasShip(members, ShipId.Hiryuu, RemodelTier.KaiNi);
				bool dd = HasShipType(members, 2, ShipTypes.Destroyer);

				return souryuuFlag && hiryuu && dd;
			}

			case 262: // B33
			{
				return CountSpecific(members, new[]
				{
					(ShipId.Fusou, RemodelTier.Base),
					(ShipId.Yamashiro, RemodelTier.Base),
					(ShipId.Mogami, RemodelTier.Base),
					(ShipId.Shigure, RemodelTier.Base),
					(ShipId.Michishio, RemodelTier.Base),
				}) == 5;
			}

			case 276: // B44
			{
				return CountSpecific(members, new[]
				{
					(ShipId.Hiei, RemodelTier.Base),
					(ShipId.Kirishima, RemodelTier.Base),
					(ShipId.Nagara, RemodelTier.Base),
					(ShipId.Akatsuki, RemodelTier.Base),
					(ShipId.Ikazuchi, RemodelTier.Base),
					(ShipId.Inazuma, RemodelTier.Base),
				}) == 6;
			}

			case 290: // B128
			{
				return HasFlagship(members, ShipId.Hiei);
			}

			case 298: // B124
			{
				return CountSpecific(members, new[]
				{
					(ShipId.Akebono, RemodelTier.Base),
					(ShipId.Ushio, RemodelTier.Base),
					(ShipId.Sazanami, RemodelTier.Base),
					(ShipId.Oboro, RemodelTier.Base),
				}) >= 2;
			}

			case 831: // SB43
			{
				bool flagCondition = HasFlagship(members, ShipTypes.LightCruiser, ShipTypes.LightAircraftCarrier,
					ShipTypes.SeaplaneTender);
				bool escorts = HasShipType(members, 4, ShipTypes.Destroyer, ShipTypes.Escort);

				return flagCondition && escorts;
			}

			case 832: // SB44
			{
				bool naganami = HasFlagship(members, ShipId.Naganami);
				bool escorts = CountSpecific(members, new[]
				{
					(ShipId.Takanami, RemodelTier.Base),
					(ShipId.Okinami, RemodelTier.Base),
					(ShipId.Kishinami, RemodelTier.Base),
					(ShipId.Asashimo, RemodelTier.Base),
				}) >= 3;

				return naganami && escorts;
			}

			case 833: // B139
			{
				bool avOrLha = HasShipType(members, 1, ShipTypes.SeaplaneTender, ShipTypes.AmphibiousAssaultShip);

				return avOrLha;
			}

			case 856: // B99
			{
				bool nagatoFlag = HasFlagship(members, ShipId.Nagato, RemodelTier.KaiNi);
				bool mutsu = HasShip(members, ShipId.Mutsu, RemodelTier.Kai);

				return nagatoFlag && mutsu;
			}

			case 859: // B102
			{
				bool iseFlag = HasFlagship(members, ShipId.Ise);
				bool hyuugaFlag = HasFlagship(members, ShipId.Hyuuga);

				bool iseSecond = HasShipAtIndex(members, 1, ShipId.Ise);
				bool hyuugaSecond = HasShipAtIndex(members, 1, ShipId.Hyuuga);

				bool iseLevel = members.Any(s => s?.MasterShip.BaseShip().ShipId == ShipId.Ise && s.Level >= 50);
				bool hyuugaLevel = members.Any(s => s?.MasterShip.BaseShip().ShipId == ShipId.Hyuuga && s.Level >= 50);

				bool dd = HasShipType(members, 2, ShipTypes.Destroyer);
				bool cl = HasShipType(members, 1, ShipTypes.LightCruiser);

				return (iseFlag && hyuugaSecond || hyuugaFlag && iseSecond)
							 && iseLevel && hyuugaLevel && dd && cl;
			}

			case 863: // B104
			{
				bool fumizuki = HasShip(members, ShipId.Fumizuki, RemodelTier.KaiNi);
				bool satsuki = HasShip(members, ShipId.Satsuki, RemodelTier.KaiNi);
				bool minazuki = HasShip(members, ShipId.Minazuki, RemodelTier.Kai);
				bool nagatsuki = HasShip(members, ShipId.Nagatsuki, RemodelTier.Kai);

				return fumizuki && satsuki && minazuki && nagatsuki;
			}

			case 865: // B106
			{
				bool saratoga = members[0].MasterShip.ShipId == ShipId.SaratogaMkII;

				return saratoga;
			}

			case 874: // B110
			{
				bool cl = members.Any(s => s?.MasterShip.ShipType == ShipTypes.LightCruiser);
				bool av = members.Any(s => s?.MasterShip.ShipType == ShipTypes.SeaplaneTender);
				bool cvl = members.Any(s => s?.MasterShip.ShipType == ShipTypes.LightAircraftCarrier);

				return cl && av && cvl;
			}

			case 876: // B111
			{
				bool tatsuta = members[0].MasterShip.ShipId switch
				{
					ShipId.TatsutaKai => true,
					ShipId.TatsutaKaiNi => true,
					_ => false,
				};
				bool escorts = members.Count(s => s?.MasterShip.ShipType switch
				{
					ShipTypes.Destroyer => true,
					ShipTypes.Escort => true,
					_ => false
				}) >= 3;

				return tatsuta && escorts;
			}

			case 877: // B112
			{
				bool murasame = members[0].MasterShip.ShipId == ShipId.MurasameKaiNi;
				bool escorts = members.Count(s => s?.MasterShip.ShipId switch
				{
					ShipId.YuraKaiNi => true,
					ShipId.YuudachiKaiNi => true,
					ShipId.HarusameKai => true,
					ShipId.SamidareKai => true,
					ShipId.AkizukiKai => true,
					_ => false
				}) >= 3;

				return murasame && escorts;
			}

			case 880: // B115
			{
				bool destroyers = members.Count(s => s?.MasterShip.ShipType is ShipTypes.Destroyer) >= 4;

				return destroyers;
			}

			case 885: // B118
			{
				bool ise = members.Any(s => s?.MasterShip.ShipId == ShipId.IseKaiNi);

				return ise;
			}

			case 887: // B120
			{
				bool tenryuu = members.Any(s => s?.MasterShip.ShipId == ShipId.TenryuuKaiNi);
				bool tatsuta = members.Any(s => s?.MasterShip.ShipId == ShipId.TatsutaKaiNi);
				bool destroyers = members.Count(s => s?.MasterShip.ShipType == ShipTypes.Destroyer) >= 2;

				return tenryuu && tatsuta && destroyers;
			}

			case 890: // B122
			{
				bool choukai = members.Any(s => s?.MasterShip?.ShipId == ShipId.ChoukaiKaiNi);
				bool maya = members.Any(s => s?.MasterShip?.ShipId == ShipId.MayaKaiNi);

				return choukai && maya;
			}

			case 891: // B123
			{
				bool isokaze = members.Any(s => s?.MasterShip?.ShipId == ShipId.IsokazeBKai);
				bool hamakaze = members.Any(s => s?.MasterShip?.ShipId == ShipId.HamakazeBKai);
				bool urakaze = members.Any(s => s?.MasterShip?.ShipId == ShipId.UrakazeDKai);
				bool tanikaze = members.Any(s => s?.MasterShip?.ShipId == ShipId.TanikazeDKai);

				return isokaze && hamakaze && urakaze && tanikaze;
			}

			case 892: // B126
			{
				bool yuugumo = members.Any(s => s?.MasterShip?.ShipID == (int)ShipId.YuugumoKaiNi);
				bool makigumo = members.Any(s => s?.MasterShip?.ShipID == (int)ShipId.MakigumoKaiNi);

				return yuugumo && makigumo;
			}

			case 895: // B127
			{
				bool clFlag = members[0].MasterShip.ShipType == ShipTypes.LightCruiser;

				return clFlag;
			}

			// B131
			case 896:
			{
				return memberstype.Count(t => t == ShipTypes.AviationBattleship) >= 2;
			}

			// B132
			case 897:
			{
				bool ise = members.Any(s => s?.MasterShip?.ShipID == (int)ShipId.IseKaiNi);
				bool hyuuga = members.Any(s => s?.MasterShip?.ShipID == (int)ShipId.HyuugaKaiNi);

				return ise && hyuuga;
			}

			case 904:   // |904|年(2月)|精鋭「十九駆」、躍り出る！|2-5・3-4・4-5・5-3ボスS勝利各1|要綾波改二/敷波改二
				return members.Any(s => s?.ShipID == 195) && members.Any(s => s?.ShipID == 627);

			case 913: // B143
			{
				bool shoukaku = members.Any(s => s?.MasterShip?.BaseShip().ShipID == (int)ShipId.Shoukaku);
				bool zuikaku = members.Any(s => s?.MasterShip?.BaseShip().ShipID == (int)ShipId.Zuikaku);
				bool oboro = members.Any(s => s?.MasterShip?.BaseShip().ShipID == (int)ShipId.Oboro);
				bool akigumo = members.Any(s => s?.MasterShip?.BaseShip().ShipID == (int)ShipId.Akigumo);

				return shoukaku && zuikaku && oboro && akigumo;
			}

			case 917: // B145
			{
				bool gotlandFlag = members[0]?.MasterShip?.ShipID == (int)ShipId.Gotlandandra;
				bool destroyer = members.Any(s => s?.MasterShip?.ShipType == ShipTypes.Destroyer);

				return gotlandFlag && destroyer;
			}

			case 914:   // |914|３|重巡戦隊、西へ！|4-1・4-2・4-3・4-4ボスA勝利各1|要重巡3/駆逐1
				return memberstype.Count(t => t == ShipTypes.HeavyCruiser) >= 3 &&
						memberstype.Count(t => t == ShipTypes.Destroyer) >= 1;

			case 924:   // B152
			{
				return members.Count(s => s?.MasterShip.ShipType == ShipTypes.AircraftCarrier) >= 2;

			}

			case 927: // B155
			{
				bool flag = members[0]?.MasterShip.BaseShip().ShipId == ShipId.Haguro;
				bool count = members.Count(s => s != null) <= 5;

				return flag && count;
			}

			case 929: // B156
			{
				bool flag = members[0]?.MasterShip.BaseShip().ShipId switch
				{
					ShipId.Taigei => true,
					ShipId.Jingei => true,

					_ => false
				};

				bool subs = members.Count(s => s?.MasterShip.ShipType switch
				{
					ShipTypes.Submarine => true,
					ShipTypes.SubmarineAircraftCarrier => true,

					_ => false
				}) >= 2;

				return flag && subs;
			}

			case 932: // 2103 B5
			{
				bool flag = members[0]?.MasterShip.BaseShip().ShipId == ShipId.Amatsukaze;
				bool second = members[1]?.MasterShip.BaseShip()
					.ShipId is ShipId.Yukikaze or ShipId.Tokitsukaze or ShipId.Hatsukaze;

				return flag && second;
			}

			case 928:   //|928|９|歴戦「第十方面艦隊」、全力出撃！|4-2・7-2(第二)・7-3(第二)ボスS勝利各2|要(羽黒/足柄/妙高/高雄/神風)2
				return members.Count(s =>
				{
					switch (s?.MasterShip?.NameReading)
					{
						case "はぐろ":
						case "あしがら":
						case "みょうこう":
						case "たかお":
						case "かみかぜ":
							return true;
						default:
							return false;
					}
				}) >= 2;

			case 936: // B164
			{
				return members[0].MasterShip.ShipId is ShipId.NoshiroKaiNi &&
					memberstype.Count(t => t is ShipTypes.Destroyer) >= 3;
			}

			case 937: // B165
			{
				bool akebono = members.Any(s => s?.MasterShip.ShipId == ShipId.AkebonoKaiNi);
				bool ushio = members.Any(s => s?.MasterShip.ShipId == ShipId.UshioKaiNi);

				return akebono && ushio;
			}

			case 840:   //|840|週|【節分任務】令和三年節分作戦|2-(1~3)ボスA勝利各1|要(軽母or軽巡or雷巡or練巡)旗艦/(駆逐or海防)3, 期間限定(2021/01/13～????/??/??)
				return
					new[] {
							ShipTypes.LightAircraftCarrier,
							ShipTypes.LightCruiser,
							ShipTypes.TorpedoCruiser,
							ShipTypes.TrainingCruiser }
						.Contains(memberstype.FirstOrDefault()) &&
					memberstype.Count(t => t == ShipTypes.Destroyer || t == ShipTypes.Escort) >= 3;

			case 841:   //|841|週|【節分任務】令和三年西方海域節分作戦|4-(1~3)ボスS勝利各1|要(水母2or航巡2or重巡2)旗艦, 期間限定(2021/01/13～????/??/??)
				return
					new[] {
						ShipTypes.SeaplaneTender,
						ShipTypes.HeavyCruiser,
						ShipTypes.AviationCruiser
					}.Contains(memberstype.FirstOrDefault()) &&
					memberstype.Count(t => t == memberstype.FirstOrDefault()) >= 2;

			case 843:   //|843|週|【節分拡張任務】令和三年節分作戦、全力出撃！|5-2・5-5・6-4ボスS勝利各1|要(戦艦系or空母系)旗艦/駆逐2, 期間限定(2021/01/13～????/??/??)
				return
					new[] {
						ShipTypes.Battlecruiser,
						ShipTypes.Battleship,
						ShipTypes.AviationBattleship,
						ShipTypes.LightAircraftCarrier,
						ShipTypes.AircraftCarrier,
						ShipTypes.ArmoredAircraftCarrier,
					}.Contains(memberstype.FirstOrDefault()) &&
					memberstype.Count(t => t == ShipTypes.Destroyer) >= 2;

			case 234:   // 2102 LQ1
			{
				return memberstype.Count(t => t == ShipTypes.Destroyer) >= 2 &&
					   memberstype.Count(t => t == ShipTypes.LightCruiser) >= 1;
			}

			case 238: // 2102 LQ2
			{
				return memberstype[0] is
					ShipTypes.LightCruiser or
					ShipTypes.HeavyCruiser or
					ShipTypes.AviationCruiser;
			}

			case 906: // 2103 B1
			{
				return members
					.Count(s => s?.MasterShip.ShipType is ShipTypes.Destroyer or ShipTypes.Escort) >= 3;
			}

			case 907: // 2103 B2
			{
				return members
					.Count(s => s?.MasterShip.ShipType is ShipTypes.Destroyer or ShipTypes.Escort) >= 4;
			}

			case 908: // 2103 B3
			{
				bool carrier = members.Any(s => s?.MasterShip.ShipType is
					ShipTypes.AircraftCarrier or
					ShipTypes.ArmoredAircraftCarrier or
					ShipTypes.LightAircraftCarrier);

				bool heavyCruiser = members.Any(s =>
					s?.MasterShip.ShipType is ShipTypes.HeavyCruiser or ShipTypes.AviationCruiser);

				bool lightCruiser = members.Any(s => s?.MasterShip.ShipType is ShipTypes.LightCruiser);

				return carrier && heavyCruiser && lightCruiser;
			}
		}

		return null;
	}

	private static bool HasFlagship(IEnumerable<IShipData?>? fleet, ShipId baseId, RemodelTier minRemodel = RemodelTier.Base)
	{
		IShipData? ship = fleet?.FirstOrDefault();

		if (ship == null) return false;

		return ship.MasterShip.BaseShip().ShipId == baseId && ship.MasterShip.RemodelTierTyped >= minRemodel;
	}

	private static bool HasFlagship(IEnumerable<IShipData?>? fleet, ShipTypes type, params ShipTypes[] types)
	{
		if (fleet?.FirstOrDefault() == null) return false;

		return HasShipType(fleet.Take(1), 1, type, types);
	}

	// parameter type exists to statically ensure at least 1 value
	private static bool HasShipType(IEnumerable<IShipData?>? fleet, int minCount, ShipTypes type, params ShipTypes[] types)
	{
		List<ShipTypes> typeList = types.ToList();
		typeList.Add(type);

		IEnumerable<IShipData>? ships = fleet?.Where(s => s != null)!;

		if (ships == null) return false;

		return ships.Count(s => typeList.Contains(s.MasterShip.ShipType)) >= minCount;
	}

	private static bool HasShip(IEnumerable<IShipData?>? fleet, ShipId baseId, RemodelTier minRemodel = RemodelTier.Base)
	{
		IShipData? ship = fleet?.FirstOrDefault(s => s?.MasterShip.BaseShip().ShipId == baseId);

		if (ship == null) return false;

		return ship.MasterShip.RemodelTierTyped >= minRemodel;
	}

	private static bool HasShipAtIndex(IEnumerable<IShipData?>? fleet, int index, ShipId baseId, RemodelTier minRemodel = RemodelTier.Base)
	{
		if (index == 0) return HasFlagship(fleet, baseId, minRemodel);
		if (fleet == null) return false;

		List<IShipData> ships = fleet.Where(s => s != null).ToList()!;

		if (ships.Count <= index) return false;

		IShipDataMaster? ship = ships.Skip(index).FirstOrDefault()?.MasterShip;

		if (ship == null) return false;

		return ship.BaseShip().ShipId == baseId && ship.RemodelTierTyped >= minRemodel;
	}

	private static int CountSpecific(IEnumerable<IShipData?>? fleet, IEnumerable<(ShipId BaseId, RemodelTier MinRemodel)> ships)
	{
		if (fleet == null) return 0;

		return fleet.Count(fm =>
			ships.Any(s => fm?.MasterShip.BaseShip().ShipId == s.BaseId &&
						   fm?.MasterShip.RemodelTierTyped >= s.MinRemodel));
	}
}
