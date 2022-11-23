using NsrRadarSdk;
using NsrRadarSdk.NsrTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Globalization;

namespace Radar_Project.Controls
{
    /// <summary>
    /// Interaction logic for RadarControl.xaml
    /// </summary>
    public partial class RadarControl : UserControl , INotifyPropertyChanged
    {
        private readonly Storyboard storyboard;
        private readonly List<RadarItem> radarItemList;
        private NsrRadar nsrRadar;
        private Int32 _range;
        private Double _angle;
        private string _status;

        public event PropertyChangedEventHandler PropertyChanged;        

        public Int32 Range
        {
            get => _range;
            set
            {
                if (value <= 500) _range = value;
                else throw new ArgumentOutOfRangeException();
            }
        }

       public Double Angle { get => _angle;
            set
            {
                _angle = value;
                NotifyPropertyChanged("Angle");
              
            }
        }

        public String Status { get => _status; set
            {
                _status = value;
                NotifyPropertyChanged("Status");
            } }

        private Pen _pen;
        private Brush _brush;       
        private Double _deltaAngle = 45;
        private Point _center;
        private DrawingGroup _dg;
        private List<RadarItem> _radarItems;
        public  Brush RadarBrush { get => _brush; set { _brush = value; _pen = new Pen(_brush, 1); } }

        //=================================================== Constructor ===================================================

        public RadarControl()
        {
            InitializeComponent();           

            storyboard = new Storyboard();
            radarItemList = new List<RadarItem>();

            _range = 100;
            _dg = new DrawingGroup();
            _radarItems = new List<RadarItem>();

            RadarBrush = new SolidColorBrush((Color)(ColorConverter.ConvertFromString("#42ff00")));

            DataContext = this;            

            CreateAnimation();              //Creating Animation Object

            StartAnimation();

        }

        //=========================================================== Public Methods ================================================================

        public void SectorScan(Double from, Double to)
        {
            var da = (DoubleAnimation)storyboard.Children[0];
            da.From = from;
            da.To = to;            
            da.Duration = new TimeSpan(0, 0, 2);            

        }

        /// <summary>
        /// this method will be used with servo motor
        /// </summary>
        public void RotateByAngle()
        {
            var degrees = Enumerable.Range(1, 300).ToList();
            var interval = 100;
            _ = degrees.ForEachWithDelay(i => Task.Run(() => { Angle = Convert.ToDouble(i); Debug.WriteLine(Angle); }), interval);
        }

        public void StartAnimation()
        {
            storyboard.Begin(this);
        }

        public void StopAnimation()
        {
            storyboard.Stop(this);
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
                target.DrawTarget(this, _dg);

            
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

        private void ConnectNSrRadar(Object sender, EventArgs e)
        {
            NsrSdk.Instance.Init(9000, false);
            NsrSdk.Instance.Timeout = 3000;
            NsrSdk.Instance.TargetDetect += Instance_TargetDetect;

            try
            {
                nsrRadar = NsrSdk.Instance.CreateRadar("192.168.10.121", 9600);
                nsrRadar.Connect();
            }
            catch(RadarException ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }

            if (nsrRadar.Online)
                Status = "Connected";

        }

        private void Instance_TargetDetect(NsrRadar radar, RVS_Target_List targetList)
        {
            throw new NotImplementedException();
        }

        private void Disconnect(Object sender,EventArgs e)
        {
            if (nsrRadar.Online)
                nsrRadar.DisConnect();

            Status = "Disconnected";

        }
        

        //=========================================================== Private Methods ================================================================
        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(info));
        }
        private void CreateAnimation()
        {
            var scan_animation = new DoubleAnimation();
            scan_animation.From = 0.0;
            scan_animation.To = 359.99;
            scan_animation.Duration = new TimeSpan(0,0,5);
            scan_animation.RepeatBehavior = RepeatBehavior.Forever;
            scan_animation.AutoReverse = true;

            

            var scan_keyFrame = new DoubleAnimationUsingKeyFrames()
            {
                Duration = new Duration(new TimeSpan(0, 0, 2)),
                RepeatBehavior = RepeatBehavior.Forever,
               
            };

            scan_keyFrame.KeyFrames.Add(new LinearDoubleKeyFrame() 
            {
                KeyTime = KeyTime.FromPercent(0),
                Value =0.1
            });
            scan_keyFrame.KeyFrames.Add(new LinearDoubleKeyFrame()
            {
                KeyTime = KeyTime.FromPercent(0.5), 
                Value = 1
            });
            scan_keyFrame.KeyFrames.Add(new LinearDoubleKeyFrame()
            {
                KeyTime = KeyTime.FromPercent(1.0),
                Value = 0.1
            });

           
            storyboard.Children.Add(scan_animation);
            storyboard.Children.Add(scan_keyFrame);

            Storyboard.SetTargetName(scan_keyFrame, this.SweepLine.Name);
            Storyboard.SetTargetName(scan_animation, this.SweepLine.Name);

            Storyboard.SetTargetProperty(scan_keyFrame, new PropertyPath(Path.OpacityProperty));
            Storyboard.SetTargetProperty(scan_animation, new PropertyPath("(Path.RenderTransform).(RotateTransform.Angle)"));    
            
        }       
        private void CreateRadarImage(Int32 range)
        {
            /*
            radar = new Radar(range);
        
            radar.Opacity = 0.7;
            radar.Foreground = new SolidColorBrush((Color)(ColorConverter.ConvertFromString("#42ff00")));
            Grid.SetColumn(radar, 0);
            Grid.SetRow(radar, 0);
            Grid.SetColumnSpan(radar, 2);
            Grid.SetRowSpan(radar, 2);
            grid.Children.Add(radar);
            */
        }

        //========================================================= Override Methods =====================================================================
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



    }

    /*
    class RadarRing :FrameworkElement
    {
        private Pen _pen;
        private Brush _brush;
        private Int32 _range;
        private Double _deltaAngle;
        private Point center;
        private DrawingGroup _dg;
        public  Brush Foreground { get => _brush; set { _brush = value; _pen = new Pen(_brush, 1); } }
        public Point Center => center;
        public Double Size => RenderSize.Height;
        public DrawingGroup DrawingG => _dg;
        
        public RadarRing(Double deltaAngle, Int32 range)
        {
            _deltaAngle = deltaAngle;
            _range = range;
            _dg = new DrawingGroup();
        }

       
      
        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawDrawing(_dg);

            int step = (int)(360 / _deltaAngle);

            center = new Point(RenderSize.Width / 2, RenderSize.Height / 2);

            dc.DrawEllipse(null, _pen, center, RenderSize.Width / 2, RenderSize.Height / 2);

            for (int i = 0; i < step; i++)
            {
                var angle = i * _deltaAngle;
                var p1 = GetPoint(angle, null);

                //Lines and Circles
                dc.DrawLine(_pen, center, p1);
                Double radius = RenderSize.Width * 0.5 * i / step;
                dc.DrawEllipse(null, _pen, center, radius, radius);

                //Angle Text
                FormattedText text = new FormattedText("" + i * _deltaAngle, CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, new Typeface("Pyidaungsu"), 12, Foreground);

                Point p2 = GetPoint(angle, text);
                p2.X -= text.Width / 2;
                p2.Y -= text.Height / 2;
                dc.DrawText(text, p2);

                //Distance Text
                String distance = ((_range / step) * (step - i)).ToString();
                var x = center.X + 5;
                var y = center.Y - (((RenderSize.Width / 2) / step) * (step - i));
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

            Double x = center.X + radius * Math.Sin(radAngle);
            Double y = center.Y + radius * -Math.Cos(radAngle);

            return new Point(x, y);

        }

    }
    */
}
