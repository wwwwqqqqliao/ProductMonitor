using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProductMonitor.UserControls
{
    /// <summary>
    /// WorkShopDetaUC.xaml 的交互逻辑
    /// </summary>
    public partial class WorkShopDetaUC : UserControl
    {
        public WorkShopDetaUC()
        {
            InitializeComponent();
        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            detail.Visibility= Visibility.Visible;

           
            //位移动画
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation(new Thickness(0, 100, 0, -100), new Thickness(0,0,0,0), TimeSpan.FromMilliseconds(700));
               DoubleAnimation doubleAnimation = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(700));
            
            Storyboard.SetTarget(thicknessAnimation, detailContent);
            Storyboard.SetTarget(doubleAnimation, detailContent);

            Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath(MarginProperty));
            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(OpacityProperty));
            
            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(thicknessAnimation);
            storyboard.Children.Add(doubleAnimation);
            storyboard.Begin();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            

            //位移动画
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation(new Thickness(0, 0, 0, 0), new Thickness(0, 100, 0, -100), TimeSpan.FromMilliseconds(700));
            DoubleAnimation doubleAnimation = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(700));

            Storyboard.SetTarget(thicknessAnimation, detailContent);
            Storyboard.SetTarget(doubleAnimation, detailContent);

            Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath(MarginProperty));
            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(OpacityProperty));

            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(thicknessAnimation);
            storyboard.Children.Add(doubleAnimation);
            

            storyboard.Completed += (s, ev) =>
            {
                detail.Visibility = Visibility.Collapsed;
            };

            storyboard.Begin();
        }
    }
}
