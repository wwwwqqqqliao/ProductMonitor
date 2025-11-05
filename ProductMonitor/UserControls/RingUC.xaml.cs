using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProductMonitor.UserControls
{
    /// <summary>
    /// RingUC.xaml 的交互逻辑
    /// </summary>
    public partial class RingUC : UserControl
    {
        public RingUC()
        {
            InitializeComponent();
            this.SizeChanged+= RingUC_SizeChanged;
        }

        private void RingUC_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Drug();
        }

        public double PercentValue
        {
            get { return (double)GetValue(PercentValueProperty); }
            set { SetValue(PercentValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PercentValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PercentValueProperty =
            DependencyProperty.Register("PercentValue", typeof(double), typeof(RingUC));






        //画圆环
        private void Drug()
        {
            layOutGrid.Width = Math.Min(RenderSize.Width, RenderSize.Height);
            double radius = layOutGrid.Width / 2;
            double x = radius + (radius - 3) * Math.Cos((PercentValue * 3.60 - 90) * Math.PI / 180);
            double y = radius + (radius - 3) * Math.Sin((PercentValue * 3.60 - 90) * Math.PI / 180);

            int is50 = PercentValue>50? 1:0;
            string pathStr = $"M{radius + 0.01} {3} A{radius - 3} {radius - 3} 0 {is50} 1 {x} {y}";

            var converter = TypeDescriptor.GetConverter(typeof(Geometry));
            var geometry = converter.ConvertFromString(pathStr) as Geometry;
            if (geometry != null)
            {
                path.Data = geometry;
            }
            else
            {
                path.Data = Geometry.Empty;
            }
        }

    }
}
