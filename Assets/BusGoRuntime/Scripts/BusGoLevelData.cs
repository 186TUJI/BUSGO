using System;
using System.Collections.Generic;
using UnityEngine;

namespace BusGo.Runtime
{
    [Serializable]
    public sealed class BusGoLevelData
    {
        public int level;
        public int version;
        public string levelHash = string.Empty;
        public int hardType;
        public int sum;
        public Vector3 centerDelta;
        public int colorNum;
        public int group;
        public float scale = 1f;
        public readonly List<BusGoVehicleData> vehicles = new List<BusGoVehicleData>();
        public readonly List<string> garageLines = new List<string>();
        public readonly List<string> conveyorLines = new List<string>();
        public readonly List<int> sortedVehicleIds = new List<int>();
        public readonly List<BusGoGarageData> garages = new List<BusGoGarageData>();
        public readonly List<BusGoConveyorData> conveyors = new List<BusGoConveyorData>();
        public readonly List<BusGoConveyorBlockGroupData> conveyorBlockGroups = new List<BusGoConveyorBlockGroupData>();

        public int TotalCapacity
        {
            get
            {
                var total = 0;
                for (var i = 0; i < vehicles.Count; i++)
                {
                    total += vehicles[i].Capacity;
                }
                for (var i = 0; i < garages.Count; i++)
                {
                    for (var j = 0; j < garages[i].vehicles.Count; j++)
                    {
                        total += garages[i].vehicles[j].Capacity;
                    }
                }
                for (var i = 0; i < conveyors.Count; i++)
                {
                    for (var j = 0; j < conveyors[i].vehicles.Count; j++)
                    {
                        total += conveyors[i].vehicles[j].Capacity;
                    }
                }
                return total;
            }
        }

        public void CollectActiveColors(List<int> output)
        {
            if (output == null)
            {
                return;
            }

            AddVehicleColors(vehicles, output);
            for (var i = 0; i < garages.Count; i++)
            {
                AddVehicleColors(garages[i].vehicles, output);
            }
            for (var i = 0; i < conveyors.Count; i++)
            {
                AddVehicleColors(conveyors[i].vehicles, output);
            }
        }

        private static void AddVehicleColors(List<BusGoVehicleData> source, List<int> output)
        {
            for (var i = 0; i < source.Count; i++)
            {
                var color = source[i].color;
                if (color > 0 && !output.Contains(color))
                {
                    output.Add(color);
                }
            }
        }
    }

    [Serializable]
    public sealed class BusGoVehicleData
    {
        public int id;
        public int type;
        public int usage;
        public int color;
        public Vector3 position;
        public float rotation;
        public readonly List<int> constraints = new List<int>();
        public int sourceType;
        public int sourceId = -1;

        public int Capacity
        {
            get
            {
                switch (type)
                {
                    case 1:
                        return 4;
                    case 2:
                        return 6;
                    case 3:
                        return 10;
                    default:
                        return 4;
                }
            }
        }

        public string VehicleName
        {
            get
            {
                switch (type)
                {
                    case 1:
                        return "Car";
                    case 2:
                        return "MiniBus";
                    case 3:
                        return "Bus";
                    default:
                        return "Vehicle";
                }
            }
        }
    }

    [Serializable]
    public sealed class BusGoGarageData
    {
        public int id;
        public Vector3 position;
        public float rotation;
        public readonly List<BusGoVehicleData> vehicles = new List<BusGoVehicleData>();
        public readonly List<List<int>> blockerLists = new List<List<int>>();
        public readonly List<List<int>> clearLists = new List<List<int>>();
    }

    [Serializable]
    public sealed class BusGoConveyorData
    {
        public int id;
        public Vector3 localPosition;
        public int direction;
        public readonly List<BusGoVehicleData> vehicles = new List<BusGoVehicleData>();
    }

    [Serializable]
    public sealed class BusGoConveyorBlockGroupData
    {
        public readonly List<int> blockItemIds = new List<int>();
    }
}
