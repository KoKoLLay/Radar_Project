using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Radar_Project.Controls
{
    public class CircleRadarItem : RadarItem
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

        
        public CircleRadarItem(int id)
        {
            _id = id;
           

        }
       
        static List<Point> tr_center_ls = new List<Point>();
        static List<int> id_ls = new List<int>();



        public int CompareTo(RadarItem other)
        {
            if (this.ID == other.ID)
                return 1;
            else
                return 0;
        }      

       

        public void DrawTarget(RadarControl radar, DrawingGroup dg)
        {
            using (var dc = dg.Open())
            {
                //==================== for target =================================
                Point cp = radar.AzE12XY(_azimuth,_distance);
                Point center = new Point((cp.X), (cp.Y));
                if (!_approach)
                    dc.DrawEllipse(Brushes.Green, new Pen(Brushes.Yellow, 1), new Point(center.X, center.Y), 5, 5);
                else
                    dc.DrawEllipse(Brushes.Red, new Pen(Brushes.Yellow, 1), new Point(center.X, center.Y), 5, 5);

                //=================== for trace =====================================
                Point tr_center = new Point(cp.X - (3 / 2), cp.Y - 3 / 2);
                tr_center_ls.Add(tr_center);
                id_ls.Add(_id);

                List<Point> lstFinal = new List<Point>();
                if(tr_center_ls.Count>1)
                {
                    if (id_ls.Contains(_id))
                    {
                        for(int i=0; i<id_ls.Count; i++)
                        {
                            if(id_ls[i]==_id)
                            {
                                if (lstFinal.Count > 0)
                                {
                                    int t = lstFinal.Count - 1;
                                    if((Math.Abs((tr_center_ls[i].X)-(lstFinal[t].X))<30) &&
                                        (Math.Abs((tr_center_ls[i].Y)-(lstFinal[t].Y))<30))
                                    {
                                        lstFinal.Add(tr_center_ls[i]);
                                    }
                                }
                                else
                                {
                                    lstFinal.Add(tr_center_ls[i]);
                                }
                            }
                            else if(id_ls[i]<_id - 10)
                            {
                                id_ls.Remove(id_ls[i]);
                                tr_center_ls.Remove(tr_center_ls[i]);
                            }
                        }

                        if (! _approach)                        
                            pen.Brush = Brushes.Green;  
                       


                        for (int i=0; i< lstFinal.Count-1; i ++)
                        {
                            try
                            {
                                dc.DrawLine(pen, lstFinal[i], lstFinal[i + 1]);
                            }
                            catch (ArgumentOutOfRangeException e)
                            {
                               
                                MessageBox.Show(e.Message);
                            }
                           
                            
                        }

                            
                    }

                }
            }

        }
    }
}
