using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BusGo.Runtime
{
    public static class BusGoLevelYamlParser
    {
        private static readonly Regex VectorRegex = new Regex(
            @"\{x:\s*(?<x>[-+0-9.eE]+),\s*y:\s*(?<y>[-+0-9.eE]+),\s*z:\s*(?<z>[-+0-9.eE]+)\}",
            RegexOptions.Compiled);

        public static BusGoLevelData Parse(string yaml)
        {
            if (string.IsNullOrWhiteSpace(yaml))
            {
                throw new ArgumentException("Level YAML is empty.", nameof(yaml));
            }

            var data = new BusGoLevelData();
            BusGoVehicleData currentVehicle = null;
            BusGoGarageData currentGarage = null;
            BusGoConveyorData currentConveyor = null;
            var section = string.Empty;
            var subsection = string.Empty;
            var lines = yaml.Replace("\r\n", "\n").Split('\n');

            foreach (var rawLine in lines)
            {
                var line = rawLine.TrimEnd();
                var trimmed = line.Trim();
                var indent = CountLeadingSpaces(line);
                if (trimmed.Length == 0 || trimmed.StartsWith("%", StringComparison.Ordinal))
                {
                    continue;
                }

                if (trimmed == "m_VehicleList:")
                {
                    if (section == "garage" && currentGarage != null && indent > 2)
                    {
                        subsection = "vehicles";
                    }
                    else if (section == "conveyor" && currentConveyor != null && indent > 2)
                    {
                        subsection = "vehicles";
                    }
                    else
                    {
                        section = "vehicles";
                        subsection = string.Empty;
                        currentGarage = null;
                        currentConveyor = null;
                    }

                    currentVehicle = null;
                    continue;
                }

                if (trimmed.StartsWith("m_GarageList:", StringComparison.Ordinal))
                {
                    section = trimmed == "m_GarageList: []" ? string.Empty : "garage";
                    subsection = string.Empty;
                    currentVehicle = null;
                    currentGarage = null;
                    currentConveyor = null;
                    if (section == "garage")
                    {
                        data.garageLines.Add(trimmed);
                    }
                    continue;
                }

                if (trimmed.StartsWith("m_ConveyorBeltList:", StringComparison.Ordinal))
                {
                    section = trimmed == "m_ConveyorBeltList: []" ? string.Empty : "conveyor";
                    subsection = string.Empty;
                    currentVehicle = null;
                    currentGarage = null;
                    currentConveyor = null;
                    if (section == "conveyor")
                    {
                        data.conveyorLines.Add(trimmed);
                    }
                    continue;
                }

                if (trimmed.StartsWith("m_ConveyorBeltBlockGroupList:", StringComparison.Ordinal))
                {
                    section = trimmed == "m_ConveyorBeltBlockGroupList: []" ? string.Empty : "conveyorBlocks";
                    subsection = string.Empty;
                    currentVehicle = null;
                    currentGarage = null;
                    currentConveyor = null;
                    if (section == "conveyorBlocks")
                    {
                        data.conveyorLines.Add(trimmed);
                    }
                    continue;
                }

                if (IsPostListScalar(trimmed))
                {
                    section = string.Empty;
                    subsection = string.Empty;
                    currentVehicle = null;
                    currentGarage = null;
                    currentConveyor = null;
                }

                if (section == "garage")
                {
                    data.garageLines.Add(trimmed);
                }
                else if (section == "conveyor" || section == "conveyorBlocks")
                {
                    data.conveyorLines.Add(trimmed);
                }

                if (TryReadScalar(trimmed, "m_Level:", out var levelText))
                {
                    data.level = ParseInt(levelText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_Version:", out var versionText))
                {
                    data.version = ParseInt(versionText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_LevelHash:", out var hashText))
                {
                    data.levelHash = hashText;
                    continue;
                }

                if (TryReadScalar(trimmed, "m_LevelHardType:", out var hardText))
                {
                    data.hardType = ParseInt(hardText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_Sum:", out var sumText))
                {
                    data.sum = ParseInt(sumText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_CenterDelta:", out var centerText))
                {
                    data.centerDelta = ParseVector(centerText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_ColorNum:", out var colorNumText))
                {
                    data.colorNum = ParseInt(colorNumText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_Group:", out var groupText))
                {
                    data.group = ParseInt(groupText);
                    continue;
                }

                if (TryReadScalar(trimmed, "m_Scale:", out var scaleText))
                {
                    data.scale = ParseFloat(scaleText);
                    continue;
                }

                if (TryReadScalar(trimmed, "sortIds:", out var sortText))
                {
                    if (data.sortedVehicleIds.Count == 0)
                    {
                        foreach (var id in ParseIntHexList(sortText))
                        {
                            data.sortedVehicleIds.Add(id);
                        }
                    }

                    continue;
                }

                if (section == "vehicles")
                {
                    if (TryReadScalar(trimmed, "- m_Id:", out var idText))
                    {
                        currentVehicle = new BusGoVehicleData { id = ParseInt(idText) };
                        data.vehicles.Add(currentVehicle);
                        continue;
                    }

                    if (currentVehicle != null && TryPopulateVehicleField(trimmed, currentVehicle))
                    {
                        continue;
                    }

                    continue;
                }

                if (section == "garage")
                {
                    if (indent <= 2 && TryReadScalar(trimmed, "- m_Id:", out var garageIdText))
                    {
                        currentGarage = new BusGoGarageData { id = ParseInt(garageIdText) };
                        data.garages.Add(currentGarage);
                        currentVehicle = null;
                        subsection = string.Empty;
                        continue;
                    }

                    if (currentGarage == null)
                    {
                        continue;
                    }

                    if (trimmed == "m_BList:")
                    {
                        subsection = "blockers";
                        currentVehicle = null;
                        continue;
                    }

                    if (trimmed == "m_CList:")
                    {
                        subsection = "clears";
                        currentVehicle = null;
                        continue;
                    }

                    if (subsection == "vehicles")
                    {
                        if (TryReadScalar(trimmed, "- m_Id:", out var vehicleIdText))
                        {
                            currentVehicle = new BusGoVehicleData
                            {
                                id = ParseInt(vehicleIdText),
                                sourceType = 1,
                                sourceId = currentGarage.id
                            };
                            currentGarage.vehicles.Add(currentVehicle);
                            continue;
                        }

                        if (currentVehicle != null && TryPopulateVehicleField(trimmed, currentVehicle))
                        {
                            continue;
                        }
                    }

                    if (subsection == "blockers" && TryReadScalar(trimmed, "- m_List:", out var blockerListText))
                    {
                        currentGarage.blockerLists.Add(new List<int>(ParseIntHexList(blockerListText)));
                        continue;
                    }

                    if (subsection == "clears" && TryReadScalar(trimmed, "- m_List:", out var clearListText))
                    {
                        currentGarage.clearLists.Add(new List<int>(ParseIntHexList(clearListText)));
                        continue;
                    }

                    if (TryReadScalar(trimmed, "m_Pos:", out var garagePosText))
                    {
                        currentGarage.position = ParseVector(garagePosText);
                        continue;
                    }

                    if (TryReadScalar(trimmed, "m_Rotation:", out var garageRotationText))
                    {
                        currentGarage.rotation = ParseFloat(garageRotationText);
                        continue;
                    }

                    continue;
                }

                if (section == "conveyor")
                {
                    if (indent <= 2 && TryReadScalar(trimmed, "- m_Id:", out var conveyorIdText))
                    {
                        currentConveyor = new BusGoConveyorData { id = ParseInt(conveyorIdText) };
                        data.conveyors.Add(currentConveyor);
                        currentVehicle = null;
                        subsection = string.Empty;
                        continue;
                    }

                    if (currentConveyor == null)
                    {
                        continue;
                    }

                    if (subsection == "vehicles")
                    {
                        if (TryReadScalar(trimmed, "- m_Id:", out var vehicleIdText))
                        {
                            currentVehicle = new BusGoVehicleData
                            {
                                id = ParseInt(vehicleIdText),
                                sourceType = 2,
                                sourceId = currentConveyor.id
                            };
                            currentConveyor.vehicles.Add(currentVehicle);
                            continue;
                        }

                        if (currentVehicle != null && TryPopulateVehicleField(trimmed, currentVehicle))
                        {
                            continue;
                        }
                    }

                    if (TryReadScalar(trimmed, "m_LocalPos:", out var conveyorPosText))
                    {
                        currentConveyor.localPosition = ParseVector(conveyorPosText);
                        continue;
                    }

                    if (TryReadScalar(trimmed, "m_ConveyDirection:", out var conveyorDirectionText))
                    {
                        currentConveyor.direction = ParseInt(conveyorDirectionText);
                        continue;
                    }

                    continue;
                }

                if (section == "conveyorBlocks")
                {
                    if (TryReadScalar(trimmed, "- m_BlockItemList:", out var blockListText))
                    {
                        var group = new BusGoConveyorBlockGroupData();
                        group.blockItemIds.AddRange(ParseIntHexList(blockListText));
                        data.conveyorBlockGroups.Add(group);
                    }

                    continue;
                }
            }

            return data;
        }

        private static bool TryReadScalar(string line, string prefix, out string value)
        {
            if (line.StartsWith(prefix, StringComparison.Ordinal))
            {
                value = line.Substring(prefix.Length).Trim();
                return true;
            }

            value = string.Empty;
            return false;
        }

        private static bool TryPopulateVehicleField(string line, BusGoVehicleData vehicle)
        {
            if (TryReadScalar(line, "m_Type:", out var typeText))
            {
                vehicle.type = ParseInt(typeText);
                return true;
            }

            if (TryReadScalar(line, "m_Usage:", out var usageText))
            {
                vehicle.usage = ParseInt(usageText);
                return true;
            }

            if (TryReadScalar(line, "m_Color:", out var colorText))
            {
                vehicle.color = ParseInt(colorText);
                return true;
            }

            if (TryReadScalar(line, "m_Pos:", out var posText))
            {
                vehicle.position = ParseVector(posText);
                return true;
            }

            if (TryReadScalar(line, "m_Rotation:", out var rotationText))
            {
                vehicle.rotation = ParseFloat(rotationText);
                return true;
            }

            if (TryReadScalar(line, "m_ConstraintList:", out var constraintText))
            {
                vehicle.constraints.Clear();
                vehicle.constraints.AddRange(ParseIntHexList(constraintText));
                return true;
            }

            return false;
        }

        private static int CountLeadingSpaces(string line)
        {
            var count = 0;
            while (count < line.Length && line[count] == ' ')
            {
                count++;
            }

            return count;
        }

        private static bool IsPostListScalar(string line)
        {
            return line.StartsWith("m_Sum:", StringComparison.Ordinal)
                || line.StartsWith("m_CenterDelta:", StringComparison.Ordinal)
                || line.StartsWith("m_ColorNum:", StringComparison.Ordinal)
                || line.StartsWith("m_SortPassengerGuideIds:", StringComparison.Ordinal)
                || line.StartsWith("m_Group:", StringComparison.Ordinal)
                || line.StartsWith("m_Scale:", StringComparison.Ordinal)
                || line.StartsWith("m_GameCarSortInfoList:", StringComparison.Ordinal);
        }

        private static int ParseInt(string value)
        {
            return int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }

        private static float ParseFloat(string value)
        {
            return float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        private static Vector3 ParseVector(string value)
        {
            var match = VectorRegex.Match(value);
            if (!match.Success)
            {
                return Vector3.zero;
            }

            return new Vector3(
                ParseFloat(match.Groups["x"].Value),
                ParseFloat(match.Groups["y"].Value),
                ParseFloat(match.Groups["z"].Value));
        }

        private static IEnumerable<int> ParseIntHexList(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
            {
                yield break;
            }

            hex = hex.Trim();
            var slash = hex.IndexOf('/');
            if (slash >= 0)
            {
                hex = hex.Substring(0, slash);
            }

            if (hex.Length % 8 != 0)
            {
                yield break;
            }

            for (var offset = 0; offset < hex.Length; offset += 8)
            {
                var b0 = Convert.ToInt32(hex.Substring(offset, 2), 16);
                var b1 = Convert.ToInt32(hex.Substring(offset + 2, 2), 16);
                var b2 = Convert.ToInt32(hex.Substring(offset + 4, 2), 16);
                var b3 = Convert.ToInt32(hex.Substring(offset + 6, 2), 16);
                yield return b0 | (b1 << 8) | (b2 << 16) | (b3 << 24);
            }
        }
    }
}
