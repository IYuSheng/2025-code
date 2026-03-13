using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;
using Sunny.UI;
using System.Drawing;
using System.Net;

namespace LJ_Unity
{
    public partial class Form1 : UIForm
    {
        // 新增字段
        private AdvantechAIService _aiService;
        private const int AIChannelStart = 3;
        private const int AIChannelCount = 1;
        private const int AISampleInterval = 100; // 100ms采样间隔

        // 导入Windows API函数
        [DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll")]
        private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        private Process unityProcess;
        private Panel panelUnityContainer;
        private UdpClient udpClient;
        private IPEndPoint unityEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8888);
        private const int localUdpPort = 8889; // 本地监听端口

        public Form1()
        {
            InitializeComponent();
            // 禁用自动缩放，改为手动处理 DPI
            this.AutoScaleMode = AutoScaleMode.Dpi;
            // 确保控件布局正确
            this.ResizeRedraw = true;
            CreateUnityContainer();
            InitializeUdpClient(); // 初始化UDP客户端
            CheckUnityAndConnect(); // 启动时检测 Unity 并连接
        }

        // 检测 Unity 是否启动并连接 Udp
        private void CheckUnityAndConnect()
        {
            Task.Run(() =>
            {
                int retryCount = 0;
                while (retryCount < 5) // 最大重试5次
                {
                    if (IsUnityRunning())
                    {
                        SendCommandToUnity("CONNECT");

                        // 等待确认
                        var ackReceived = WaitForAck(2000); // 等待2秒
                        if (ackReceived)
                        {
                            MessageBox.Show("连接Unity确认成功");
                            return;
                        }
                        retryCount++;
                    }
                    Thread.Sleep(2000);
                }
            });
        }

        // 添加等待确认方法
private bool WaitForAck(int timeoutMs)
{
    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
    Stopwatch sw = Stopwatch.StartNew();
    
    while (sw.ElapsedMilliseconds < timeoutMs)
    {
        if (udpClient.Available > 0)
        {
            byte[] receivedBytes = udpClient.Receive(ref remoteEP);
            return Encoding.UTF8.GetString(receivedBytes) == "ACK";
        }
        Thread.Sleep(100);
    }
    return false;
}

        // 检测 Unity 进程是否运行
        private bool IsUnityRunning()
        {
            Process[] processes = Process.GetProcessesByName("che");
            return processes.Length > 0;
        }

        // ================ UDP客户端初始化 ================
        private void InitializeUdpClient()
        {
            try
            {
                // 创建UDP客户端并绑定本地端口
                udpClient = new UdpClient(localUdpPort);
                udpClient.Client.ReceiveTimeout = 2000; // 设置2秒超时

                // 启动接收线程
                Task.Run(() => ReceiveDataFromUnity());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"UDP初始化失败: {ex.Message}");
            }
        }



        // 发送指令给 Unity
        private void SendCommandToUnity(string command)
        {
            try
            {
                byte[] buffer = Encoding.UTF8.GetBytes(command);
                udpClient.Send(buffer, buffer.Length, unityEndPoint);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送失败: {ex.Message}");
            }
        }

        // 接收 Unity 数据
        private void ReceiveDataFromUnity()
        {
            IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
            while (true)
            {
                try
                {
                    // 异步接收数据
                    byte[] receivedBytes = udpClient.Receive(ref remoteEP);
                    string jsonData = Encoding.UTF8.GetString(receivedBytes);

                    // 更新UI
                    SensorData data = JsonConvert.DeserializeObject<SensorData>(jsonData);
                    UpdateUI(data);
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                {
                    // 正常超时，继续循环
                    continue;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"接收异常: {ex.Message}");
                    if (!IsUnityRunning()) CheckUnityAndConnect();
                }
            }
        }

        private bool _warningDisplayed = false; // 首次警告标志
        private bool _hasEverExceeded = false;  // 曾超过阈值标志

        private void check(SensorData data)
        {
            // 偏移量计算（单位：°，添加注释说明转换逻辑）
            // 假设 data.BiJiao 是原始脉冲值，通过公式转换为角度（°）
            float deviation = Math.Abs(data.BiJiao - 50500) / 512.0f / 200.0f * 360.0f;

            // 新增逻辑：偏移量≥20时视为正常（不显示、不更新）
            if (deviation >= 20)
            {
                PianYi.Text = ""; // 清空显示
                PianYi.ForeColor = Color.Green; // 保持正常颜色
                _warningDisplayed = false; // 重置警告标志
                return; // 提前退出，不再处理后续逻辑
            }

            // 显示偏移量（仅在<20时显示）
            PianYi.Text = $"{deviation:F3}°";

            if (deviation > 5.50) // 警告阈值区间：5.50 < 偏移量 < 20
            {
                PianYi.ForeColor = Color.Red;
                _hasEverExceeded = true;

                if (!_warningDisplayed)
                {
                    // 发送命令给Unity
                    SendCommandToUnity("1");

                    _warningDisplayed = true;

                    this.Invoke(new Action(() => {
                        MessageBox.Show(
                            $"警告：角度偏移量异常！\n" +
                            $"基准值：180°（原始值）\n" +
                            $"当前角度值：{data.BiJiao / 512.0f / 200.0f * 360.0f:F3}°\n" +
                            $"偏移量：{deviation:F3}°\n\n" +
                            $"请立即检查设备角度状态！",
                            "角度异常警告",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }));
                }
            }
            else
            {
                PianYi.ForeColor = Color.Green;
                _warningDisplayed = false; // 偏移量恢复正常时重置标志
            }
        }

        // 更新界面
        private void UpdateUI(SensorData data)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<SensorData>(UpdateUI), data);
                return;
            }

            // 更新速度
            Speed_Lable.Text = $"{data.speed:F2}°/S";

            // 更新位置
            Position_Lable.Text = $"{(data.position / 360.0f):F2}R";

            // 更新温度
            Temperature_Lable.Text = "27℃";

            // 更新湿度
            Hum_Lable.Text = "52%";

            //更新效率
            Xiaolv.Text = $"{data.xiaolv}株/小时";

            //更新待种
            YiZhong.Text = $"{data.daizhong}株";

            //更新已种
            WeiZhong.Text = $"{data.yizhong}株";

            //更新偏移量
            //PianYi.Text = $"{Math.Abs(data.BiJiao - 48300)}";
            check(data);
        }

        // 创建 Unity 容器
        private void CreateUnityContainer()
        {
            panelUnityContainer = new Panel
            {
                Dock = DockStyle.None,
                BorderStyle = BorderStyle.None,
                // 恢复默认焦点属性
                TabStop = true
            };
            this.Controls.Add(panelUnityContainer);
        }

        // 窗体加载时启动 Unity EXE 并嵌入
        private void Form1_Load(object sender, EventArgs e)
        {
            StartUnityExe(@"C:\Users\admin\Desktop\lj\che");
            pictureBox1.BackgroundImage = Image.FromFile("C:\\Users\\admin\\source\\repos\\LJ_Unity\\LJ_Unity\\Resources\\lj_background.png");

            // 配置 Timer 每秒更新一次时间
            timer1.Interval = 1000; // 1000 毫秒 = 1 秒
            timer1.Start();
        }
        private void StartUnityExe(string exePath)
        {
            try
            {
                unityProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = exePath,
                        WindowStyle = ProcessWindowStyle.Normal,
                        Arguments = "-popupwindow" 
                    }
                };
                unityProcess.Start();

                // 等待窗口初始化
                Thread.Sleep(1000);

                // 获取 Unity 窗口句柄
                IntPtr unityWindowHandle = FindWindow(null, "che");

                if (unityWindowHandle != IntPtr.Zero)
                {
                    // 仅进行最基本的窗口嵌入
                    SetParent(unityWindowHandle, uiPanel1.Handle);
                    MoveWindow(unityWindowHandle, 0, 0, uiPanel1.Width, uiPanel1.Height, true);
                }
                else
                {
                    MessageBox.Show("未找到Unity窗口！");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动Unity失败: {ex.Message}");
            }
        }

        // 窗体大小调整时处理
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (unityProcess != null && !unityProcess.HasExited)
            {
                IntPtr unityWindowHandle = FindWindow(null, "che");
                if (unityWindowHandle != IntPtr.Zero)
                {
                    MoveWindow(unityWindowHandle, 0, 0, uiPanel1.Width, uiPanel1.Height, true);
                }
            }
        }

        // 窗体关闭时关闭 Unity 进程
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (unityProcess != null && !unityProcess.HasExited)
            {
                unityProcess.Kill();
            }
            udpClient?.Close();
            base.OnFormClosing(e);
        }  

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Owner = this;
            f2.Show();
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            // 获取用户输入的速度值
            string speedValue = Speed_Text.Text;

            // 检查输入是否为空
            if (string.IsNullOrEmpty(speedValue))
            {
                MessageBox.Show("请输入速度值！");
                return;
            }

            // 检查输入是否为有效数字
            if (float.TryParse(speedValue, out float speed))
            {
                // 检查速度值是否在 0-40 之间
                if (speed >= 0 && speed <= 99)
                {
                    SendCommandToUnity(speed.ToString());
                }
                else
                {
                    MessageBox.Show("速度值必须在 0 到 99 之间！");
                }
            }
            else
            {
                MessageBox.Show("请输入有效的数字！");
            }
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {
            SendCommandToUnity("60"); //启动按钮
        }

        private void uiButton4_Click(object sender, EventArgs e)
        {
            SendCommandToUnity("0"); // 停止
        }

        private void uiTextBox1_TextChanged(object sender, EventArgs e)
        {
            //设定速度
        }

        private void uiTrackBar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void uiTextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void uiTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.toolStripStatusLabel3.Text = "当前时间：" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");
        }

        private void Position_Lable_Click(object sender, EventArgs e)
        {

        }

        private void uiTextBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiLabel1_Click(object sender, EventArgs e)
        {

        }

        private void uiSwitch1_ValueChanged(object sender, bool value)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void uiTextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiLabel1_Click_1(object sender, EventArgs e)
        {

        }

        private void Speed_Lable_Click(object sender, EventArgs e)
        {

        }

        private void Temperature_Lable_Click(object sender, EventArgs e)
        {

        }
    }

    // 定义传感器数据结构
    [System.Serializable]
    public class SensorData
    {
        public float speed;
        public float position;
        public float temperature;
        public float humidity;
        public float xiaolv;
        public float daizhong;
        public float yizhong;
        public float linkp;
        public float BiJiao;
    }
}