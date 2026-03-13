namespace LJ_Unity
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Sunny.UI.UIButton uiButton3;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.button4 = new System.Windows.Forms.Button();
            this.uiButton1 = new Sunny.UI.UIButton();
            this.Speed_Lable = new Sunny.UI.UILabel();
            this.Position_Lable = new Sunny.UI.UILabel();
            this.Temperature_Lable = new Sunny.UI.UILabel();
            this.Hum_Lable = new Sunny.UI.UILabel();
            this.uiTextBox1 = new Sunny.UI.UITextBox();
            this.uiTextBox2 = new Sunny.UI.UITextBox();
            this.uiTextBox3 = new Sunny.UI.UITextBox();
            this.uiTextBox4 = new Sunny.UI.UITextBox();
            this.uiTextBox6 = new Sunny.UI.UITextBox();
            this.uiTextBox7 = new Sunny.UI.UITextBox();
            this.uiTextBox8 = new Sunny.UI.UITextBox();
            this.Xiaolv = new Sunny.UI.UILabel();
            this.YiZhong = new Sunny.UI.UILabel();
            this.WeiZhong = new Sunny.UI.UILabel();
            this.uiButton4 = new Sunny.UI.UIButton();
            this.Speed_Text = new Sunny.UI.UITextBox();
            this.uiButton2 = new Sunny.UI.UIButton();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.uiTextBox5 = new Sunny.UI.UITextBox();
            this.PianYi = new Sunny.UI.UILabel();
            uiButton3 = new Sunny.UI.UIButton();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // uiButton3
            // 
            uiButton3.Cursor = System.Windows.Forms.Cursors.Hand;
            uiButton3.FillColor = System.Drawing.Color.ForestGreen;
            resources.ApplyResources(uiButton3, "uiButton3");
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 45;
            uiButton3.TipsFont = new System.Drawing.Font("宋体", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            uiButton3.Click += new System.EventHandler(this.uiButton3_Click);
            // 
            // button4
            // 
            resources.ApplyResources(this.button4, "button4");
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // uiButton1
            // 
            this.uiButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton1.FillColor = System.Drawing.Color.SeaGreen;
            this.uiButton1.FillColor2 = System.Drawing.Color.SeaGreen;
            resources.ApplyResources(this.uiButton1, "uiButton1");
            this.uiButton1.Name = "uiButton1";
            this.uiButton1.Radius = 45;
            this.uiButton1.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton1.Click += new System.EventHandler(this.uiButton1_Click);
            // 
            // Speed_Lable
            // 
            resources.ApplyResources(this.Speed_Lable, "Speed_Lable");
            this.Speed_Lable.ForeColor = System.Drawing.Color.DarkGreen;
            this.Speed_Lable.Name = "Speed_Lable";
            this.Speed_Lable.Click += new System.EventHandler(this.Speed_Lable_Click);
            // 
            // Position_Lable
            // 
            resources.ApplyResources(this.Position_Lable, "Position_Lable");
            this.Position_Lable.ForeColor = System.Drawing.Color.DarkGreen;
            this.Position_Lable.Name = "Position_Lable";
            this.Position_Lable.Click += new System.EventHandler(this.Position_Lable_Click);
            // 
            // Temperature_Lable
            // 
            resources.ApplyResources(this.Temperature_Lable, "Temperature_Lable");
            this.Temperature_Lable.ForeColor = System.Drawing.Color.DarkGreen;
            this.Temperature_Lable.Name = "Temperature_Lable";
            this.Temperature_Lable.Click += new System.EventHandler(this.Temperature_Lable_Click);
            // 
            // Hum_Lable
            // 
            resources.ApplyResources(this.Hum_Lable, "Hum_Lable");
            this.Hum_Lable.ForeColor = System.Drawing.Color.DarkGreen;
            this.Hum_Lable.Name = "Hum_Lable";
            // 
            // uiTextBox1
            // 
            this.uiTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox1, "uiTextBox1");
            this.uiTextBox1.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox1.Name = "uiTextBox1";
            this.uiTextBox1.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox1.ShowText = false;
            this.uiTextBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiTextBox1.Watermark = "";
            this.uiTextBox1.TextChanged += new System.EventHandler(this.uiTextBox1_TextChanged_1);
            // 
            // uiTextBox2
            // 
            this.uiTextBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox2, "uiTextBox2");
            this.uiTextBox2.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox2.Name = "uiTextBox2";
            this.uiTextBox2.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox2.ShowText = false;
            this.uiTextBox2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiTextBox2.Watermark = "";
            this.uiTextBox2.TextChanged += new System.EventHandler(this.uiTextBox2_TextChanged);
            // 
            // uiTextBox3
            // 
            this.uiTextBox3.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox3, "uiTextBox3");
            this.uiTextBox3.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox3.Name = "uiTextBox3";
            this.uiTextBox3.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox3.ShowText = false;
            this.uiTextBox3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiTextBox3.Watermark = "";
            // 
            // uiTextBox4
            // 
            this.uiTextBox4.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox4, "uiTextBox4");
            this.uiTextBox4.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox4.Name = "uiTextBox4";
            this.uiTextBox4.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox4.ShowText = false;
            this.uiTextBox4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiTextBox4.Watermark = "";
            // 
            // uiTextBox6
            // 
            this.uiTextBox6.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox6, "uiTextBox6");
            this.uiTextBox6.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox6.Name = "uiTextBox6";
            this.uiTextBox6.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox6.ShowText = false;
            this.uiTextBox6.SymbolSize = 10;
            this.uiTextBox6.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox6.Watermark = "";
            this.uiTextBox6.TextChanged += new System.EventHandler(this.uiTextBox6_TextChanged);
            // 
            // uiTextBox7
            // 
            this.uiTextBox7.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox7, "uiTextBox7");
            this.uiTextBox7.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox7.Name = "uiTextBox7";
            this.uiTextBox7.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox7.ShowText = false;
            this.uiTextBox7.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox7.Watermark = "";
            // 
            // uiTextBox8
            // 
            this.uiTextBox8.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox8, "uiTextBox8");
            this.uiTextBox8.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox8.Name = "uiTextBox8";
            this.uiTextBox8.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox8.ShowText = false;
            this.uiTextBox8.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox8.Watermark = "";
            // 
            // Xiaolv
            // 
            resources.ApplyResources(this.Xiaolv, "Xiaolv");
            this.Xiaolv.ForeColor = System.Drawing.Color.DarkGreen;
            this.Xiaolv.Name = "Xiaolv";
            this.Xiaolv.Click += new System.EventHandler(this.uiLabel1_Click);
            // 
            // YiZhong
            // 
            resources.ApplyResources(this.YiZhong, "YiZhong");
            this.YiZhong.ForeColor = System.Drawing.Color.DarkGreen;
            this.YiZhong.Name = "YiZhong";
            // 
            // WeiZhong
            // 
            resources.ApplyResources(this.WeiZhong, "WeiZhong");
            this.WeiZhong.ForeColor = System.Drawing.Color.DarkGreen;
            this.WeiZhong.Name = "WeiZhong";
            // 
            // uiButton4
            // 
            this.uiButton4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton4.FillColor = System.Drawing.Color.DarkRed;
            resources.ApplyResources(this.uiButton4, "uiButton4");
            this.uiButton4.Name = "uiButton4";
            this.uiButton4.Radius = 45;
            this.uiButton4.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton4.Click += new System.EventHandler(this.uiButton4_Click);
            // 
            // Speed_Text
            // 
            resources.ApplyResources(this.Speed_Text, "Speed_Text");
            this.Speed_Text.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.Speed_Text.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
            this.Speed_Text.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.Speed_Text.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.Speed_Text.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
            this.Speed_Text.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.Speed_Text.ButtonStyleInherited = false;
            this.Speed_Text.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Speed_Text.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.Speed_Text.Icon = global::LJ_Unity.Properties.Resources.辣椒;
            this.Speed_Text.Name = "Speed_Text";
            this.Speed_Text.Radius = 10;
            this.Speed_Text.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.Speed_Text.RectSize = 2;
            this.Speed_Text.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.Speed_Text.ScrollBarHandleWidth = 20;
            this.Speed_Text.ScrollBarStyleInherited = false;
            this.Speed_Text.ShowText = false;
            this.Speed_Text.Style = Sunny.UI.UIStyle.Custom;
            this.Speed_Text.Symbol = 61639;
            this.Speed_Text.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.Speed_Text.Watermark = "";
            this.Speed_Text.TextChanged += new System.EventHandler(this.uiTextBox1_TextChanged);
            // 
            // uiButton2
            // 
            this.uiButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiButton2.FillColor = System.Drawing.Color.SeaGreen;
            resources.ApplyResources(this.uiButton2, "uiButton2");
            this.uiButton2.Name = "uiButton2";
            this.uiButton2.Radius = 45;
            this.uiButton2.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiButton2.Click += new System.EventHandler(this.uiButton2_Click);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            resources.ApplyResources(this.toolStripStatusLabel1, "toolStripStatusLabel1");
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right)));
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            resources.ApplyResources(this.toolStripStatusLabel2, "toolStripStatusLabel2");
            this.toolStripStatusLabel2.Spring = true;
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            resources.ApplyResources(this.toolStripStatusLabel3, "toolStripStatusLabel3");
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabel3});
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.statusStrip1_ItemClicked);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // uiPanel1
            // 
            this.uiPanel1.BackgroundImage = global::LJ_Unity.Properties.Resources.辣椒;
            this.uiPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.uiPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            resources.ApplyResources(this.uiPanel1, "uiPanel1");
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Radius = 45;
            this.uiPanel1.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.uiPanel1.RectSize = 2;
            this.uiPanel1.Style = Sunny.UI.UIStyle.Custom;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiPanel1.Click += new System.EventHandler(this.uiPanel1_Click);
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // uiTextBox5
            // 
            this.uiTextBox5.Cursor = System.Windows.Forms.Cursors.IBeam;
            resources.ApplyResources(this.uiTextBox5, "uiTextBox5");
            this.uiTextBox5.ForeColor = System.Drawing.Color.SeaGreen;
            this.uiTextBox5.Name = "uiTextBox5";
            this.uiTextBox5.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None;
            this.uiTextBox5.ShowText = false;
            this.uiTextBox5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiTextBox5.Watermark = "";
            this.uiTextBox5.TextChanged += new System.EventHandler(this.uiTextBox5_TextChanged);
            // 
            // PianYi
            // 
            resources.ApplyResources(this.PianYi, "PianYi");
            this.PianYi.ForeColor = System.Drawing.Color.DarkGreen;
            this.PianYi.Name = "PianYi";
            this.PianYi.Click += new System.EventHandler(this.uiLabel1_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.uiTextBox5);
            this.Controls.Add(this.PianYi);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Xiaolv);
            this.Controls.Add(this.WeiZhong);
            this.Controls.Add(this.YiZhong);
            this.Controls.Add(this.uiTextBox8);
            this.Controls.Add(this.uiTextBox7);
            this.Controls.Add(this.uiTextBox6);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.uiPanel1);
            this.Controls.Add(this.uiTextBox4);
            this.Controls.Add(this.uiTextBox3);
            this.Controls.Add(this.uiTextBox2);
            this.Controls.Add(this.uiTextBox1);
            this.Controls.Add(this.Hum_Lable);
            this.Controls.Add(this.Temperature_Lable);
            this.Controls.Add(this.Position_Lable);
            this.Controls.Add(this.Speed_Lable);
            this.Controls.Add(this.Speed_Text);
            this.Controls.Add(this.uiButton4);
            this.Controls.Add(uiButton3);
            this.Controls.Add(this.uiButton2);
            this.Controls.Add(this.uiButton1);
            this.Controls.Add(this.button4);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.RectColor = System.Drawing.Color.Maroon;
            this.TitleColor = System.Drawing.Color.Maroon;
            this.TitleFont = new System.Drawing.Font("宋体", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TitleForeColor = System.Drawing.Color.Snow;
            this.TitleHeight = 50;
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 1280, 720);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button4;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILabel Speed_Lable;
        private Sunny.UI.UILabel Position_Lable;
        private Sunny.UI.UILabel Temperature_Lable;
        private Sunny.UI.UILabel Hum_Lable;
        private Sunny.UI.UITextBox uiTextBox1;
        private Sunny.UI.UITextBox uiTextBox2;
        private Sunny.UI.UITextBox uiTextBox3;
        private Sunny.UI.UITextBox uiTextBox4;
        private Sunny.UI.UITextBox uiTextBox6;
        private Sunny.UI.UITextBox uiTextBox7;
        private Sunny.UI.UITextBox uiTextBox8;
        private Sunny.UI.UILabel Xiaolv;
        private Sunny.UI.UILabel YiZhong;
        private Sunny.UI.UILabel WeiZhong;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UITextBox Speed_Text;
        private Sunny.UI.UIButton uiButton2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Timer timer1;
        private Sunny.UI.UIPanel uiPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Sunny.UI.UITextBox uiTextBox5;
        private Sunny.UI.UILabel PianYi;
    }
}

