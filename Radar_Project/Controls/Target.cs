using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Radar_Project.Controls
{
    public class Target : ITarget
    {
        int _id;
        double _distance;
        double _azimuth;
        double _elevation;
        bool _depart;
        bool _approach;
        DateTime _created = DateTime.Now;
        private Pen pen = new Pen(Brushes.Red, 1);
        

        public int ID => _id;
        public double Azimuth { 
            get => _azimuth;
            set
            {
                _azimuth = value;
                while (_azimuth < 0)
                {
                    _azimuth += 360;

                }
                if (_azimuth >= 360)
                    _azimuth %= 360;
            }
        }
        public double Elevation { get => _elevation; set => _elevation = value; }
        public double Distance { get => _distance; set => _distance = value; }
        public bool Approach { get => _approach; set => _approach = value; }
        public bool Depart { get => _depart; set => _depart = value; }
        public DateTime Created { get => _created; set => _created = value; }

        
        public Target(int id)
        {
            _id = id;          

        }
       
        static List<Point> tr_center_ls = new List<Point>();
        static List<int> id_ls = new List<int>();



        public int CompareTo(ITarget other)
        {
            if (this.ID == other.ID)
                return 1;
            else
                return 0;
        }      

       

    }
}
