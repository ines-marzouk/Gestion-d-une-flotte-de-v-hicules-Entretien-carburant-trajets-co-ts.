using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal record VehicleReport(
        Vehicle Vehicle,
        float FuelCost,
        float MaintenanceCost,
        float TotalDistance,
        float ConsumptionL100,
        float CostPerKm)
    {
        public float TotalCost => FuelCost + MaintenanceCost;
    }
}
