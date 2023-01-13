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
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Threading;
using System.Windows.Input;

namespace Radar_Project.Controls
{
    /// <summary>
    /// Interaction logic for RadarControl.xaml
    /// </summary>
    public partial class RadarControl : UserControl , INotifyPropertyChanged
    {
        private readonly Storyboard storyboard;
        //private readonly List<RadarItem> radarItemList;
        private NsrRadar nsrRadar;
        private Int32 _range;
        private Double _cal;
        private string _status;
        private Pen _pen;
        private Brush _brush;
        private Double _deltaAngle = 45;
        private Point _center;
        private DrawingGroup _dg;
        private ObservableCollection<ITarget> _radarTargets;
        public event PropertyChangedEventHandler PropertyChanged;
        private bool trackFlag,_online;       
        private Pen pen;
        private List<Point> tr_center_ls; 
        private List<int> id_ls;        

        public Int32 Range
        {
            get => _range;
            set
            {
                if (value <= 500) _range = value;
                else throw new ArgumentOutOfRangeException();
            }
        }
        public Double Cal { get => _cal; 
            set
            {
                if (_cal != value)
                {
                    _cal = value;
                    NotifyPropertyChanged("Cal");
                }              
              
            }
        }
        public bool Online { get => _online; set
            {
                _online = value;
                NotifyPropertyChanged("Online");
            } }
        public ObservableCollection<ITarget> Targets
        {
            get => _radarTargets;
            set
            {
                if (_radarTargets != value)
                {
                    _radarTargets = value;
                    NotifyPropertyChanged("Targets");
                }
                   

            }
        }       
        
        public  Brush RadarBrush { get => _brush; set { _brush = value; _pen = new Pen(_brush, 1); } }
       
        public Boolean TrackFlag { get => trackFlag;
            set
            {
                if (trackFlag != value)
                {
                    trackFlag = value;
                    NotifyPropertyChanged("TrackFlag");
                }
                   

            }
        }

        public event EventHandler RadarTargetUpdated;

       

        //=================================================== Constructor ===================================================

        public RadarControl()
        {
            InitializeComponent();

            
            storyboard = new Storyboard();   
            pen = new Pen(Brushes.Red, 1);
            tr_center_ls = new List<Point>();
            id_ls = new List<int>();
           
            _dg = new DrawingGroup();
            _radarTargets = new ObservableCollection<ITarget>();
            RadarBrush = new SolidColorBrush((Color)(ColorConverter.ConvertFromString("#42ff00")));

            DataContext = this;            

            CreateAnimation();              //Creating Animation Object            

        }


        //=========================================================== Public Methods ================================================================

        public void SectorScan( )
        {
            storyboard.Stop(this);

            var da = (DoubleAnimation)storyboard.Children[0];
            da.From = _cal-45;
            da.To = _cal+45;            
            da.Duration = new TimeSpan(0, 0, 2);

            storyboard.Begin(this, true);

        }

        /// <summary>
        /// this method will be used with servo motor
        /// </summary>
        public void RotateByAngle()
        {
            var degrees = Enumerable.Range(1, 300).ToList();
            var interval = 100;
            _ = degrees.ForEachWithDelay(i => Task.Run(() => { Cal = Convert.ToDouble(i); Debug.WriteLine(Cal); }), interval);
        }

        public void StartAnimation()
        {
            storyboard.Begin(this,true);
        }

        public void StopAnimation()
        {          
            storyboard.Stop(this);
            
        }     

        public void AddItem(ITarget item)
        {
            Boolean bFlag = true;

            for (int i = 0; i < _radarTargets.Count; i++)
            {
                if (_radarTargets[i].ID == item.ID)
                {
                    _radarTargets[i] = item;
                    bFlag = false;

                    RadarTargetUpdated?.Invoke(this, null);

                }

            }
            if (bFlag)
                _radarTargets.Add(item);

            DrawTargets();
        }      

        public void CreateRadarInstance()
        {
            NsrSdk.Instance.CleanUp();

            NsrSdk.Instance.Init(9000, false);
            NsrSdk.Instance.Timeout = 3000;
            NsrSdk.Instance.TargetDetect += Radar_TargetDetect;
            try
            {
                NsrSdk.Instance.StartReceiveBroadcast(RadarBroadcast);
                nsrRadar = NsrSdk.Instance.CreateRadar("192.168.10.122", 8100);
                Online = true;
                this.StartAnimation();
            }
            catch(RadarException ex)
            {
                MessageBox.Show(ex.Message);
            }
          
        }
       
        public void Disconnect()
        {
            if (nsrRadar.Online)
                nsrRadar.DisConnect();

            nsrRadar = null;
            NsrSdk.Instance.CleanUp();

            Online = false;

        }

        public void ClearPPITargets()
        {
            using (var dc = _dg.Open())
            {
                //do nothing...
            }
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
            scan_animation.From = -45.0; //0.0
            scan_animation.To =  45.0;   //359.99
            scan_animation.Duration = new TimeSpan(0,0,2);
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
        /// <summary>
        /// Get x,y points of circle according to input angle
        /// </summary>
        /// <param name="angle"></param>
        /// <param name="text"></param>
        /// <returns></returns>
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

        private void Radar_TargetDetect(NsrRadar radar, RVS_Target_List targetList)
        {
            DateTime now = DateTime.Now;
            foreach(var item in targetList.Targets)
            {
                int id = (int)item.Id;

                Target target = new Target(id);
                target.Azimuth = Math.Round(item.AzimuthAngle,2);

                // north offset 
                if (_cal < 0)
                {
                    target.Azimuth = target.Azimuth + (int)(360.0 + _cal);
                }
                else
                    target.Azimuth += (int)_cal;

                target.Distance = Math.Round( item.Distance,2);

                target.Speed = Math.Round( item.SpeedY,2);               
               
                if(item.SpeedY < 0 )
                    target.Approach = true;  
                else
                    target.Approach = false;

                this.Dispatcher.BeginInvoke(new Action(() => AddItem(target)));

               // Debug.WriteLine("Target is Added");
               

            }
        }

        private void RadarBroadcast(NsrRadar radar, ref RVS_PARAM_BROADCAST info)
        {
            if(radar.Online == true)
            {
                this.Dispatcher.BeginInvoke(new Action(() =>                        //clear target list and PPI Scope
                {
                    _radarTargets.Clear();
                    DrawTargets();
                }));
            }

           

        }

        private Point AzE12XY(Double azimuth, Double distance)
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
        private void DrawTargets()
        {
            using (var dc = _dg.Open())
            {
                foreach (var item in _radarTargets)
                {
                    //==================== for target =================================
                    Point cp = AzE12XY(item.Azimuth, item.Distance);
                    Point center = new Point((cp.X), (cp.Y));
                    Brush brush = null;

                    if (!item.Approach)
                        brush = Brushes.Green;
                    else
                        brush = Brushes.Red;

                    dc.DrawEllipse(brush, new Pen(Brushes.Yellow, 1), new Point(center.X, center.Y), 5, 5);

                    if (item.Track)   //trackFlag
                    {
                        item.TrackPoints.Add(center);

                        if (item.TrackPoints.Count > 1)
                        {
                           for(int i=0; i< item.TrackPoints.Count; i+=3)
                           {
                                
                              dc.DrawEllipse(brush, new Pen(Brushes.Yellow, 1), new Point(item.TrackPoints[i].X, item.TrackPoints[i].Y), 5, 5);
                                  
                           }
                               
                        }

                        if(item.TrackPoints.Count > 50)
                        {
                            item.TrackPoints.RemoveAt(0);
                        }


                        /*
                        //=================== for trace =====================================
                        Point tr_center = new Point(cp.X - (3 / 2), cp.Y - 3 / 2);
                        tr_center_ls.Add(tr_center);
                        id_ls.Add(item.ID);

                        List<Point> lstFinal = new List<Point>();
                        if (tr_center_ls.Count > 1)
                        {
                            if (id_ls.Contains(item.ID))
                            {
                                for (int i = 0; i < id_ls.Count; i++)
                                {
                                    if (id_ls[i] == item.ID)
                                    {
                                        if (lstFinal.Count > 0)
                                        {
                                            int t = lstFinal.Count - 1;
                                            if ((Math.Abs((tr_center_ls[i].X) - (lstFinal[t].X)) < 30) &&
                                                (Math.Abs((tr_center_ls[i].Y) - (lstFinal[t].Y)) < 30))
                                            {
                                                lstFinal.Add(tr_center_ls[i]);
                                            }
                                        }
                                        else
                                        {
                                            lstFinal.Add(tr_center_ls[i]);
                                        }
                                    }
                                    else if (id_ls[i] < item.ID - 10)
                                    {
                                        id_ls.Remove(id_ls[i]);
                                        tr_center_ls.Remove(tr_center_ls[i]);
                                    }
                                }

                                if (item.Approach)
                                    pen.Brush = Brushes.Red;

                                for (int i = 0; i < lstFinal.Count - 1; i++)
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

                        */
                    }


                }

            }
        }   

        private Boolean HitTestVisual(Point target, Point pt)
        {
            var X = Math.Round(target.X, 0);
            var Y = Math.Round(target.Y, 0);
            var offset = 30;

            //Debug.WriteLine("t.X={0},t.Y={1}", X, Y);

            if(pt.X > X-offset && pt.X < X + offset)
            {
                if(pt.Y > Y-offset && pt.Y < Y + offset)
                {
                    //var str = string.Format("t {0},{1} and m {2},{3}", X, Y, pt.X, pt.Y);
                    //Debug.WriteLine(str);

                    return true;
                }
            }
            return false;
        }
       
      
       
        //========================================================= Override Methods =====================================================================
        /// <summary>
        /// Rendering Radar Ring, Angle and Sectors
        /// </summary>
        /// <param name="dc"></param>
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
                FormattedText text = new FormattedText("" + (i * _deltaAngle), CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, new Typeface("Pyidaungsu"), 12, Brushes.Yellow);

                Point p2 = GetPoint(angle, text);
                p2.X -= text.Width / 2;
                p2.Y -= text.Height / 2;
                dc.DrawText(text, p2);

                //Distance Text
                String distance = (_range / step * (step - i)).ToString();
                var x = _center.X + 5;
                var y = _center.Y - (RenderSize.Width / 2 / step * (step - i));
                FormattedText dis_txt = new FormattedText(distance + "m", CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, new Typeface("Pyidaungsu"), 12, Brushes.Yellow);

                dc.DrawText(dis_txt, new Point(x, y));
            }
            
        }

       

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
           var pt = e.GetPosition(this);        

           foreach(var item in _radarTargets)
           {
                var target = AzE12XY(item.Azimuth, item.Distance);
                if (HitTestVisual(target, pt))
                {
                    if (item.Track == true)
                    {
                        item.Track = false;
                        item.TrackPoints.Clear();
                    }
                        
                    else
                        item.Track = true;
                }

           }

            //var item = _radarTargets.AsEnumerable<ITarget>().Where(i =>
            //{
            //    var target = AzE12XY(i.Azimuth, i.Distance);

            //    return HitTestVisual(target,pt);

            //}).FirstOrDefault();

            //if(item!=null)
            //{
            //    if (item.Track == true)
            //        item.Track = false;
            //    else
            //        item.Track = true;
                
            //}
                         


        }

        //private DrawingVisual GetVisual(Point pt)
        //{
        //    HitTestResult result = VisualTreeHelper.HitTest(this, pt);

        //    return result.VisualHit as DrawingVisual;
        //}

        //public HitTestResultBehavior MyCallback(HitTestResult result)
        //{
        //    if(result.VisualHit.GetType()== typeof(DrawingContext))
        //    {
        //        var drawObj = (DrawingVisual)result.VisualHit;
                
        //        using(var dc = drawObj.RenderOpen())
        //        {
        //            dc.DrawEllipse(Brushes.DeepPink, new Pen(Brushes.Yellow, 1), new Point(pt.X, pt.Y), 5, 5);
        //        }

        //    }
        //    return HitTestResultBehavior.Stop;
        //}


    }

    
    
}
