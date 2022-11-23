using System;
using System.Collections;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Diagnostics;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Globalization;

namespace Radar_Project
{
    /*
    public class Radar : FrameworkElement
    {
        private Pen _pen;
        private Brush _brush;
        private Int32 _range;
        private Double _deltaAngle=45;
        private Point _center;
        private DrawingGroup _dg;
        private List<RadarItem> _radarItems;
        public Brush Foreground { get => _brush; set { _brush = value; _pen = new Pen(_brush, 1); } }      
        
        

        public Radar(Int32 range)
        {          
            _range = range;
            _dg = new DrawingGroup();
            _radarItems = new List<RadarItem>();
        }

       
        public Point AzE12XY(Double azimuth, Double distance)
        {
            var Hand = (RenderSize.Height / 2);
            var dd = Hand / _range;
            var dis = (Double)(dd * distance);
            Double x, y;

            if (azimuth >= 0 && azimuth <= 180)
            {
                x = _center.X + (Double)(dis * Math.Sin(Math.PI * azimuth / 180));
                y = _center.Y - (Double)(dis * Math.Cos(Math.PI * azimuth / 180));
            }
            else
            {
                x = _center.X - (Double)(dis * -Math.Sin(Math.PI * azimuth / 180));
                y = _center.Y - (Double)(dis * Math.Cos(Math.PI * azimuth / 180));
            }

            return new Point(x, y);
        }

        public void AddItem(RadarItem item)
        {
            Boolean bFlag = true;

            for (int i = 0; i < _radarItems.Count; i++)
            {
                if (_radarItems[i].ID == item.ID)
                {
                    _radarItems[i] = item;
                    bFlag = false;
                }

            }
            if (bFlag)
                _radarItems.Add(item);

            DrawTargets();
        }
        public void DrawTargets()
        {
            foreach (var target in _radarItems)
                target.DrawTarget(this,_dg);

            //CircleRadarItem item = new CircleRadarItem(1, 100, 45, 20, 5, false, true, DateTime.Now);
            //item.DrawTarget(this, _dg) ;
        }

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawDrawing(_dg);

            int step = (int)(360 / _deltaAngle);

            _center = new Point(RenderSize.Width / 2, RenderSize.Height / 2);

            dc.DrawEllipse(null, _pen, _center, RenderSize.Width / 2, RenderSize.Height / 2);

            for (int i = 0; i < step; i++)
            {
                var angle = i * _deltaAngle;
                var p1 = GetPoint(angle, null);

                //Lines and Circles
                dc.DrawLine(_pen, _center, p1);
                Double radius = RenderSize.Width * 0.5 * i / step;
                dc.DrawEllipse(null, _pen, _center, radius, radius);

                //Angle Text
                FormattedText text = new FormattedText("" + i * _deltaAngle, CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, new Typeface("Pyidaungsu"), 12, Foreground);

                Point p2 = GetPoint(angle, text);
                p2.X -= text.Width / 2;
                p2.Y -= text.Height / 2;
                dc.DrawText(text, p2);

                //Distance Text
                String distance = ((_range / step) * (step - i)).ToString();
                var x = _center.X + 5;
                var y = _center.Y - (((RenderSize.Width / 2) / step) * (step - i));
                FormattedText dis_txt = new FormattedText(distance + "m", CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, new Typeface("Pyidaungsu"), 12, Brushes.Yellow);

                dc.DrawText(dis_txt, new Point(x, y));
            }
        }

        private Point GetPoint(Double angle, FormattedText text)
        {
            // Point center = new Point(RenderSize.Width / 2, RenderSize.Height / 2);
            Double radius = RenderSize.Width / 2;
            Double radAngle = angle * Math.PI / 180;

            if (text != null)
            {
                radius += Math.Max(text.Width / 2, text.Height / 2);
            }

            Double x = _center.X + radius * Math.Sin(radAngle);
            Double y = _center.Y + radius * -Math.Cos(radAngle);

            return new Point(x, y);

        }


    }
    */
}