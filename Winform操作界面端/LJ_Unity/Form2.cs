using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Sunny.UI;

namespace LJ_Unity
{
    public partial class Form2 : UIForm
    {
        // 数据采集相关字段
        private AdvantechAIService _aiService;
        private const int AIChannelStart = 3;
        private const int AIChannelCount = 1;
        private const int AISampleInterval = 50; // 100ms采样间隔
        private DateTime _startTime = DateTime.Now;
        private const int MaxDataPoints = 1200; // 最大数据点数
        private Queue<DataPoint> _dataBuffer = new Queue<DataPoint>();
        private readonly object _bufferLock = new object();
        private DateTime _lastUpdateTime = DateTime.MinValue;
        private const int UpdateInterval = 400; // 200ms更新间隔

        // 阈值相关字段
        private const double Threshold = 0.02; // 阈值设置为±0.02g
        private bool _isWarningShown = false;

        public Form2()
        {
            InitializeComponent();
            InitializeChart();
            InitializeAIService();
            timer2.Interval = UpdateInterval;
            timer2.Start();
        }

        public struct DataPoint
        {
            public DateTime Timestamp { get; }
            public double Value { get; }

            public DataPoint(DateTime timestamp, double value)
            {
                Timestamp = timestamp;
                Value = value;
            }
        }
        private void InitializeChart()
        {
            // 清除默认系列
            chart1.Series.Clear();

            // 优化绘制性能
            chart1.ChartAreas[0].CursorX.IsUserSelectionEnabled = false;
            chart1.ChartAreas[0].CursorY.IsUserSelectionEnabled = false;
            chart1.ChartAreas[0].AxisX.ScaleView.SmallScrollSize = 10;

            // 启用双缓冲
            chart1.GetType().GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance)
            .SetValue(chart1, true, null);

            // 禁用不必要的视觉效果
            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas[0].ShadowOffset = 0;

            // 创建新的数据系列
            Series voltageSeries = new Series("Accel");
            voltageSeries.ChartType = SeriesChartType.FastLine;
            voltageSeries.Color = Color.Blue;
            voltageSeries.XValueType = ChartValueType.DateTime;
            voltageSeries.YValueType = ChartValueType.Double;
            chart1.Series.Add(voltageSeries);

            // 配置坐标轴
            chart1.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            // 设置 Y 轴标签格式为保留两位小数
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "F2";
            chart1.ChartAreas[0].AxisX.Title = "时间";
            chart1.ChartAreas[0].AxisY.Title = "加速度";

            // 设置初始显示范围（最后30秒）
            chart1.ChartAreas[0].AxisX.Minimum = DateTime.Now.AddSeconds(-30).ToOADate();
            chart1.ChartAreas[0].AxisX.Maximum = DateTime.Now.ToOADate();
            // 在原有基础上添加以下优化设置
            chart1.ChartAreas[0].AxisX.IsMarginVisible = false;
            chart1.ChartAreas[0].AxisY.IsMarginVisible = false;
            voltageSeries.BorderWidth = 1;
            voltageSeries.SmartLabelStyle.Enabled = false;

            // 设置固定Y轴范围（示例：-5g ~ +5g）
            chart1.ChartAreas[0].AxisY.Minimum = -0.04;
            chart1.ChartAreas[0].AxisY.Maximum = 0.04;

            // 固定网格间隔（示例：每1g一条网格线）
            chart1.ChartAreas[0].AxisY.Interval = 0.01;

            this.Controls.Add(uiLabel1);

            // 确保标签在最前
            uiLabel1.BringToFront();
        }

        private void InitializeAIService()
        {

            try
            {
                _aiService = new AdvantechAIService(
                    "USB-4711A,BID#0",
                    @"C:\Users\admin\Desktop\USB471.xml"
                );

                _aiService.OnDataAcquired += data =>
                {
                    // 直接写入缓冲区，不立即更新UI
                    lock (_bufferLock)
                    {
                        _dataBuffer.Enqueue(new DataPoint(DateTime.Now, data[0]));
                    }
                };

                _aiService.StartAcquisition(AIChannelStart, AIChannelCount, AISampleInterval);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"数据采集初始化失败: {ex.Message}");
            }
        }

        // 修改UpdateChart方法
        private void UpdateChart(double value)
        {
            // 将数据存入缓冲区
            lock (_bufferLock)
            {
                _dataBuffer.Enqueue(new DataPoint(DateTime.Now, value));
            }
        }

        // 添加定时器组件（在窗体设计器中添加timer1，设置Interval=200）
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (!chart1.IsHandleCreated) return;

            List<DataPoint> pointsToAdd = new List<DataPoint>();
            lock (_bufferLock)
            {
                while (_dataBuffer.Count > 0)
                {
                    pointsToAdd.Add(_dataBuffer.Dequeue());
                }
            }

            if (pointsToAdd.Count == 0) return;

            // 检查是否超过阈值
            //CheckThreshold(pointsToAdd);

            // 批量更新图表
            chart1.SuspendLayout();
            try
            {
                Series voltageSeries = chart1.Series["Accel"];
                DateTime lastTime = DateTime.MinValue;
                double yMin = double.MaxValue;
                double yMax = double.MinValue;

                foreach (var point in pointsToAdd)
                {
                    voltageSeries.Points.AddXY(point.Timestamp, point.Value);
                    lastTime = point.Timestamp;

                    // 记录极值
                    if (point.Value < yMin) yMin = point.Value;
                    if (point.Value > yMax) yMax = point.Value;
                }

                // 控制数据总量
                while (voltageSeries.Points.Count > MaxDataPoints)
                {
                    voltageSeries.Points.RemoveAt(0);
                }

                // 自动调整坐标轴
                if (lastTime != DateTime.MinValue)
                {
                    // X轴保持最近30秒 
                    chart1.ChartAreas[0].AxisX.Minimum = lastTime.AddSeconds(-30).ToOADate();
                    chart1.ChartAreas[0].AxisX.Maximum = lastTime.ToOADate();
                }
            }
            finally
            {
                chart1.ResumeLayout();
            }
            if (pointsToAdd.Count > 0)
            {
                // 获取最后一个数据点
                var lastPoint = pointsToAdd[pointsToAdd.Count - 1];

                // 更新显示标签（保留两位小数）
                uiLabel1.Text = $"{lastPoint.Value:F6} g";
            }
        }

        //// 新增阈值检测方法
        //private void CheckThreshold(List<DataPoint> points)
        //{
        //    foreach (var point in points)
        //    {
        //        if (Math.Abs(point.Value) > Threshold)
        //        {
        //            if (!_isWarningShown)
        //            {
        //                // 显示警告
        //                MessageBox.Show($"加速度超过阈值！当前值: {point.Value:F6} g", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                _isWarningShown = true;
        //            }
        //        }
        //        else
        //        {
        //            _isWarningShown = false;
        //        }
        //    }
        //}

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _aiService?.Dispose();
            base.OnFormClosing(e);
        }

        private void uiLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}