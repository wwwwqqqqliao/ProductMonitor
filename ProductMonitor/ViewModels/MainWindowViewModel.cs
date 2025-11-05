using Microsoft.VisualBasic;
using Modbus.Device;
using ProductMonitor.Models;
using ProductMonitor.UserControls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ProductMonitor.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public MainWindowViewModel()
        {
            EnviromentList = new ObservableCollection<EnviromentModel>
            {
                new EnviromentModel() {  EnItemName="关照", EnItemValue=170 },
                new EnviromentModel() {  EnItemName="温度", EnItemValue=200 } ,
                new EnviromentModel() {  EnItemName="湿度", EnItemValue=34 } ,
                new EnviromentModel() {  EnItemName="CO2", EnItemValue=100 } ,
                new EnviromentModel() {  EnItemName="噪音", EnItemValue=100 } ,
                new EnviromentModel() {  EnItemName="气压", EnItemValue=66 } ,
                new EnviromentModel() {  EnItemName="时间", EnItemValue=100 } ,
           };
            //从串口设备读取数据(异步)
            Task.Run(() =>
            {
                while (true)
                {
                    
                    using (SerialPort serialPort = new SerialPort("COM8", 9600, Parity.None, 8, StopBits.One))
                    {
                        serialPort.Open();

                        Modbus.Device.IModbusMaster master = Modbus.Device.ModbusSerialMaster.CreateRtu(serialPort);
                        ushort[] value = master.ReadHoldingRegisters(1, 0, 6);

                        Application.Current.Dispatcher.Invoke(() => 
                        {
                            for (int i = 0; i < 6; i++)
                            {
                                EnviromentList[i].EnItemValue = value[i];
                            }


                        });
                       
                    }
                    Thread.Sleep(500);
                }
            });

            ////从串口设备写入数据(异步)
            //Task.Run(() =>
            //{
            //    while (true)
            //    {


            //        using (SerialPort serialPort = new SerialPort("COM8", 9600, Parity.None, 8, StopBits.One))
            //        {
            //            serialPort.Open();
            //            Modbus.Device.IModbusMaster master = Modbus.Device.ModbusSerialMaster.CreateRtu(serialPort);
            //            ushort[] value =new ushort[6] { 120, 130, 140, 150, 160, 170 };
            //            master.WriteMultipleRegisters(1, 0, value);
            //        }
            //    }
            //});





            #region 测试读取数据
            //ushort startAddr = 0;
            //ushort readLen= 5;

            //using (SerialPort serialPort = new SerialPort("COM8", 9600, Parity.None, 8, StopBits.One))
            //{
            //    serialPort.Open();
            //   IModbusMaster master = ModbusSerialMaster.CreateRtu(serialPort);
            // // bool[] coils = master.ReadCoils (1, startAddr, readLen);

            //    for (int i = 0; i < readLen; i++)
            //    {
            //        EnviromentList[i].EnItemValue = coils[i] ? 1 : 0;
            //    }
            //}
            #endregion




            AlarmModels = new List<AlarmModel>
            {
                new AlarmModel() { Num="01", Msg="温度大于40度", Time=DateTime.Now.ToString(), Duration=10},
                new AlarmModel() { Num="02", Msg="温度大于50度", Time=DateTime.Now.ToString(), Duration=100},
                new AlarmModel() { Num="03", Msg="温度大于45度", Time=DateTime.Now.ToString(), Duration=120},
                new AlarmModel() { Num="04", Msg="温度大于30度", Time=DateTime.Now.ToString(), Duration=104},
                new AlarmModel() { Num="05", Msg="温度大于48度", Time=DateTime.Now.ToString(), Duration=90}

            };

            DeviceList = new List<Device>
            {
                new Device(){ DeviceItem="01电压" , Value=21.2},
                new Device(){ DeviceItem="02气压" , Value=20.2},
                new Device(){ DeviceItem="03油压" , Value=51.2},
                new Device(){ DeviceItem="04电流" , Value=81.2},
                new Device(){ DeviceItem="05水流" , Value=25.2},
                new Device(){ DeviceItem="06" , Value=21.2},

            };

            RaderList = new List<RaderModel>
            {
                new RaderModel() { ItemName="飞机" , Value=56 },
                new RaderModel() { ItemName="雨刮" , Value=76 },
                new RaderModel() { ItemName="电机" , Value=87 },
                new RaderModel() { ItemName="q1" , Value=14 },
                new RaderModel() { ItemName="q1" , Value=44 },
            };

            StuffOutWorkList = new List<StuffOutWorkModel>
            {
                new StuffOutWorkModel()  {  StuffName="q1", Position="操作员", OutWorkCount=12 },
                new StuffOutWorkModel()  {  StuffName="q2", Position="操作员", OutWorkCount=102 },
                new StuffOutWorkModel()  {  StuffName="q3", Position="操作员", OutWorkCount=12 },
                new StuffOutWorkModel()  {  StuffName="q4", Position="操作员", OutWorkCount=130 }
            };


            WorkShopList = new List<WorkShopModel>()
            {
                new WorkShopModel(){ WorkShopName="电镀1", WorkingCount=20, StopCount=21, WaitCount =22, WrongCount =23},
                new WorkShopModel(){ WorkShopName="电镀2", WorkingCount=31, StopCount=32, WaitCount =33, WrongCount =34},
                new WorkShopModel(){ WorkShopName="电镀3", WorkingCount=35, StopCount=36, WaitCount =37, WrongCount =38},
                new WorkShopModel(){ WorkShopName="电镀4", WorkingCount=50, StopCount=51, WaitCount =52, WrongCount =53},

            };
             
            MachineList = new List<MachineModel>()
            {
                new MachineModel(){ MachineName="Q01", PlantCount=800, FinishCount=244, OrderNo=11, Status="作业1"},
                new MachineModel(){ MachineName="Q02", PlantCount=800, FinishCount=244, OrderNo=12, Status="作业2"},
                new MachineModel(){ MachineName="Q03", PlantCount=800, FinishCount=244, OrderNo=13, Status="作业3"},
                new MachineModel(){ MachineName="Q04", PlantCount=800, FinishCount=254, OrderNo=14, Status="作业"},
                new MachineModel(){ MachineName="Q05", PlantCount=800, FinishCount=246, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q06", PlantCount=800, FinishCount=254, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q07", PlantCount=800, FinishCount=242, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q08", PlantCount=800, FinishCount=294, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q09", PlantCount=800, FinishCount=244, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q10", PlantCount=800, FinishCount=644, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q11", PlantCount=800, FinishCount=644, OrderNo=12, Status="作业"},
                new MachineModel(){ MachineName="Q12", PlantCount=800, FinishCount=444, OrderNo=12, Status="作业"},

            };




          

        }

        private UserControl monitorUC;

        public UserControl MonitorUC
        {
            get
            {
                if (monitorUC == null)
                {
                    monitorUC = new MonitorUC();
                }
                return monitorUC;
            }
            set
            {
                monitorUC = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("MonitorUC"));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        #region 时间日期

        public string Time { get { return DateTime.Now.ToString("HH:mm"); } }
        public string Date { get { return DateTime.Now.ToString("D"); } }
        public string Week
        {
            get
            {
                int i = (int)DateTime.Now.DayOfWeek;
                string[] week = new string[7] { "星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期日", };
                return week[i];
            }
        }


        //机台总数          
        private string machineCount = "0298";
        public string MachineCount
        {
            get { return machineCount; }
            set
            {
                machineCount = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("MachineCount"));
                }
            }
        }

        //生成计数          
        private string productCount = "3321";
        public string ProductCount
        {
            get { return productCount; }
            set
            {
                productCount = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("ProductCount"));
                }
            }
        }


        //不良计数          
        private string badCount = "309";
        public string BadCount
        {
            get { return badCount; }
            set
            {
                badCount = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs(" BadCount"));
                }
            }
        }

        #endregion

        #region 环境监控数据
        private ObservableCollection<EnviromentModel> enviromentList;
        /// <summary>
        /// 环境监控数据
        /// </summary>
        public ObservableCollection<EnviromentModel> EnviromentList
        {
            get { return enviromentList; }
            set
            {
                enviromentList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("EnviromentList"));
                }
            }
        }


        #endregion



        #region 视图模型
        private List<AlarmModel> alarmModels;
        public List<AlarmModel> AlarmModels
        {
            get { return alarmModels; }
            set
            {
                alarmModels = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("AlarmModels"));
                }
            }
        }
        #endregion

        #region 设备集合
        private List<Device> deviceList;
        public List<Device> DeviceList
        {
            get { return deviceList; }
            set
            {
                deviceList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("DeviceList"));
                }
            }
        }
        #endregion

        #region 雷达数据
        private List<RaderModel> raderList;

        public List<RaderModel> RaderList
        {
            get { return raderList; }
            set
            {
                raderList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("RaderList"));
                }
            }
        }
        #endregion

        #region 人力
        private List<StuffOutWorkModel> stuffOutWorkList;

        public List<StuffOutWorkModel> StuffOutWorkList
        {
            get { return stuffOutWorkList; }
            set
            {
                stuffOutWorkList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("StuffOutWorkList"));
                }
            }
        }


        #endregion

        #region 工作车间

        private List<WorkShopModel> workShopList;
        public List<WorkShopModel> WorkShopList
        {
            get { return workShopList; }
            set
            {
                workShopList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("WorkShopList"));
                }
            }
        }


        #endregion

        #region 机器模型

        private List<MachineModel> machineList;

        public List<MachineModel> MachineList
        {
            get { return machineList; }
            set { 
                machineList = value;

                if (PropertyChanged != null)
                {
                    PropertyChanged.Invoke(this, new PropertyChangedEventArgs("MachineList"));
                }
            }
        }

        #endregion
    }
}
