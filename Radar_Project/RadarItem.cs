using System;
using System.Windows.Media;

namespace Radar_Project
{
    public interface RadarItem : IComparable<RadarItem>
    {
        int ID { get; }
        double Azimuth { get; set; }
        double Elevation { get; set; }
        double Distance { get; set; }
        bool Approach { get; set; }
        bool Depart { get; set; }
        DateTime Created { get; }

        void DrawTarget(Radar radar, DrawingGroup dg);


    }
}
