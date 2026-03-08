using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aegis.Core.Models
{
    public class Zone
    {
        public int ZoneId { get; }
        public string Name { get; }
        public int RequiredClearance { get; }
        public int Capacity { get; }
        public bool IsEmergency { get; }
        public int? StartHour { get; }
        public int? EndHour { get; } 


        public Zone(
            int zoneId,
            string name,
            int capacity,
            int requiredClearnce = 0,
            bool isEmergency = false,
            int? startHour = null,
            int? endHour = null)
        {
            //edge cases checking
            if (capacity <= 0) throw new ArgumentException("Capacity can't be less than 1");
            if(requiredClearnce < 0) throw new ArgumentException("Required clearance can't be less than 0");
            if(name == null) throw new ArgumentNullException(nameof(name));

            if ((startHour != null) && (startHour < 0 || startHour > 23))
                throw new ArgumentException("Invalid start hour");

            if ((endHour != null)&&(endHour < 0 || endHour > 23))
                throw new ArgumentException("Invalid end hour");

            if(startHour.HasValue && endHour.HasValue && startHour >= endHour)
                throw new ArgumentException("Invalid hours");

            if ((startHour == null && endHour != null) || (startHour != null && endHour == null))
                throw new ArgumentException("Invalid hours");


            ZoneId = zoneId;
            Name = name;
            Capacity = capacity;
            RequiredClearance = requiredClearnce;
            IsEmergency = isEmergency;
            StartHour = startHour;
            EndHour = endHour;
        }
    }
}
