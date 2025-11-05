using ProductMonitor.OpCommand;
using ProductMonitor.UserControls;
using ProductMonitor.ViewModels;
using ProductMonitor.Views;
using System.Text;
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

namespace ProductMonitor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MainWindowViewModel MainWindowvm = new MainWindowViewModel();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = MainWindowvm;
        }


        #region 显示车间详情
        private void ShowDetailUC()
        {
            WorkShopDetaUC workShopDetaUC = new WorkShopDetaUC();
            MainWindowvm.MonitorUC = workShopDetaUC;

            //动画效果
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation(new Thickness(0,200,0,-200), new Thickness(0, 10, 0, -0), TimeSpan.FromMilliseconds(1000));
            DoubleAnimation doubleAnimation = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(1000));
            Storyboard.SetTarget(thicknessAnimation, workShopDetaUC);
            Storyboard.SetTarget(doubleAnimation, workShopDetaUC);
            Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath(UserControl.MarginProperty));
            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(UserControl.OpacityProperty));
            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(thicknessAnimation);
            storyboard.Children.Add(doubleAnimation);   
            storyboard.Begin();

        }

        public Command ShowDetailCmm
        {
            get
            {
                return new Command(ShowDetailUC);
            }
        }
        #endregion

        #region 关闭车间详情
        private void CloseDetailUC()
        {
            MainWindowvm.MonitorUC = null;
        }
        public Command CloseDetailCmm
        {
            get
            {
                return new Command(CloseDetailUC);
            }
        }
        #endregion

        private void btn_min_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btn_max_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Maximized;
        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
           Environment.Exit(0);
        }



        #region 弹窗配置窗口

        private void ShowSettingWin()
        {
            SettingsWindow settingsWindow = new SettingsWindow() { Owner=this};
            settingsWindow.ShowDialog();
        }

        public Command ShowSettingCmm 
        {
            get 
            {
                return new Command(ShowSettingWin);
            }
        }
        #endregion
    }
}