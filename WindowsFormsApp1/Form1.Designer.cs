namespace WindowsFormsApp1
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.tlpConnection = new System.Windows.Forms.TableLayoutPanel();
            this.lblPort = new System.Windows.Forms.Label();
            this.cbPorts = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblTemp = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tlpMid = new System.Windows.Forms.TableLayoutPanel();
            this.grpMode = new System.Windows.Forms.GroupBox();
            this.tlpMode = new System.Windows.Forms.TableLayoutPanel();
            this.lblMode = new System.Windows.Forms.Label();
            this.cboMode = new System.Windows.Forms.ComboBox();
            this.grpParams = new System.Windows.Forms.GroupBox();
            this.tlpParams = new System.Windows.Forms.TableLayoutPanel();
            this.lblPower = new System.Windows.Forms.Label();
            this.numPower = new System.Windows.Forms.NumericUpDown();
            this.lblPowerUnit = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.numTime = new System.Windows.Forms.NumericUpDown();
            this.lblTimeUnit = new System.Windows.Forms.Label();
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.tlpControl = new System.Windows.Forms.TableLayoutPanel();
            this.btnOn = new System.Windows.Forms.Button();
            this.btnOff = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.pnlLamp = new System.Windows.Forms.Panel();
            this.lblLampState = new System.Windows.Forms.Label();
            this.autoTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.grpConnection.SuspendLayout();
            this.tlpConnection.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.tlpMid.SuspendLayout();
            this.grpMode.SuspendLayout();
            this.tlpMode.SuspendLayout();
            this.grpParams.SuspendLayout();
            this.tlpParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).BeginInit();
            this.grpControl.SuspendLayout();
            this.tlpControl.SuspendLayout();
            this.pnlLamp.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(48)))), ((int)(((byte)(72)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(18, 8, 18, 6);
            this.pnlHeader.Size = new System.Drawing.Size(565, 58);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 27);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(163, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UV 灯控制系统";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitle.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lblSubtitle.Location = new System.Drawing.Point(18, 8);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Padding = new System.Windows.Forms.Padding(3, 2, 0, 0);
            this.lblSubtitle.Size = new System.Drawing.Size(155, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "串口通信 · 手动 / 自动照射";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.tlpMain);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 58);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(2);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(12, 13, 12, 13);
            this.pnlMain.Size = new System.Drawing.Size(565, 410);
            this.pnlMain.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpMain.Controls.Add(this.grpConnection, 0, 0);
            this.tlpMain.Controls.Add(this.tlpMid, 0, 1);
            this.tlpMain.Controls.Add(this.grpControl, 0, 2);
            this.tlpMain.Controls.Add(this.pnlLamp, 1, 2);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(12, 13);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(2);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 77F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(541, 384);
            this.tlpMain.TabIndex = 0;
            // 
            // grpConnection
            // 
            this.tlpMain.SetColumnSpan(this.grpConnection, 2);
            this.grpConnection.Controls.Add(this.tlpConnection);
            this.grpConnection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpConnection.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpConnection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.grpConnection.Location = new System.Drawing.Point(2, 2);
            this.grpConnection.Margin = new System.Windows.Forms.Padding(2);
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.grpConnection.Size = new System.Drawing.Size(537, 76);
            this.grpConnection.TabIndex = 0;
            this.grpConnection.TabStop = false;
            this.grpConnection.Text = "  串口连接  ";
            // 
            // tlpConnection
            // 
            this.tlpConnection.ColumnCount = 5;
            this.tlpConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpConnection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpConnection.Controls.Add(this.lblPort, 0, 0);
            this.tlpConnection.Controls.Add(this.cbPorts, 1, 0);
            this.tlpConnection.Controls.Add(this.btnRefresh, 2, 0);
            this.tlpConnection.Controls.Add(this.btnConnect, 3, 0);
            this.tlpConnection.Controls.Add(this.pnlStatus, 4, 0);
            this.tlpConnection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpConnection.Location = new System.Drawing.Point(8, 23);
            this.tlpConnection.Margin = new System.Windows.Forms.Padding(2);
            this.tlpConnection.Name = "tlpConnection";
            this.tlpConnection.RowCount = 1;
            this.tlpConnection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConnection.Size = new System.Drawing.Size(521, 47);
            this.tlpConnection.TabIndex = 0;
            // 
            // lblPort
            // 
            this.lblPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPort.Location = new System.Drawing.Point(2, 6);
            this.lblPort.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(32, 34);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "串口号";
            // 
            // cbPorts
            // 
            this.cbPorts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPorts.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.cbPorts.FormattingEnabled = true;
            this.cbPorts.Location = new System.Drawing.Point(47, 11);
            this.cbPorts.Margin = new System.Windows.Forms.Padding(2);
            this.cbPorts.Name = "cbPorts";
            this.cbPorts.Size = new System.Drawing.Size(149, 25);
            this.cbPorts.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(220)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnRefresh.Location = new System.Drawing.Point(204, 11);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(48, 24);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(264, 10);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(63, 27);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "连接";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblTemp);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatus.Location = new System.Drawing.Point(335, 2);
            this.pnlStatus.Margin = new System.Windows.Forms.Padding(2);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Padding = new System.Windows.Forms.Padding(9, 6, 0, 6);
            this.pnlStatus.Size = new System.Drawing.Size(184, 43);
            this.pnlStatus.TabIndex = 4;
            // 
            // lblTemp
            // 
            this.lblTemp.AutoSize = true;
            this.lblTemp.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTemp.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblTemp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(100)))), ((int)(((byte)(120)))));
            this.lblTemp.Location = new System.Drawing.Point(9, 23);
            this.lblTemp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTemp.Name = "lblTemp";
            this.lblTemp.Size = new System.Drawing.Size(82, 17);
            this.lblTemp.TabIndex = 1;
            this.lblTemp.Text = "CH1 温度：--";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(80)))), ((int)(((byte)(40)))));
            this.lblStatus.Location = new System.Drawing.Point(9, 6);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(80, 17);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "状态：未连接";
            // 
            // tlpMid
            // 
            this.tlpMid.ColumnCount = 2;
            this.tlpMain.SetColumnSpan(this.tlpMid, 2);
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpMid.Controls.Add(this.grpMode, 0, 0);
            this.tlpMid.Controls.Add(this.grpParams, 1, 0);
            this.tlpMid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMid.Location = new System.Drawing.Point(0, 80);
            this.tlpMid.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMid.Name = "tlpMid";
            this.tlpMid.RowCount = 1;
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.Size = new System.Drawing.Size(541, 77);
            this.tlpMid.TabIndex = 1;
            // 
            // grpMode
            // 
            this.grpMode.Controls.Add(this.tlpMode);
            this.grpMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMode.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.grpMode.Location = new System.Drawing.Point(2, 2);
            this.grpMode.Margin = new System.Windows.Forms.Padding(2);
            this.grpMode.Name = "grpMode";
            this.grpMode.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.grpMode.Size = new System.Drawing.Size(255, 73);
            this.grpMode.TabIndex = 0;
            this.grpMode.TabStop = false;
            this.grpMode.Text = "  工作模式  ";
            // 
            // tlpMode
            // 
            this.tlpMode.ColumnCount = 2;
            this.tlpMode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpMode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMode.Controls.Add(this.lblMode, 0, 0);
            this.tlpMode.Controls.Add(this.cboMode, 1, 0);
            this.tlpMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMode.Location = new System.Drawing.Point(8, 23);
            this.tlpMode.Margin = new System.Windows.Forms.Padding(2);
            this.tlpMode.Name = "tlpMode";
            this.tlpMode.RowCount = 1;
            this.tlpMode.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMode.Size = new System.Drawing.Size(239, 44);
            this.tlpMode.TabIndex = 0;
            // 
            // lblMode
            // 
            this.lblMode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMode.Location = new System.Drawing.Point(2, 13);
            this.lblMode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(32, 17);
            this.lblMode.TabIndex = 0;
            this.lblMode.Text = "模式";
            // 
            // cboMode
            // 
            this.cboMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMode.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cboMode.FormattingEnabled = true;
            this.cboMode.Items.AddRange(new object[] {
            "手动模式",
            "自动模式"});
            this.cboMode.Location = new System.Drawing.Point(44, 8);
            this.cboMode.Margin = new System.Windows.Forms.Padding(2);
            this.cboMode.Name = "cboMode";
            this.cboMode.Size = new System.Drawing.Size(193, 27);
            this.cboMode.TabIndex = 1;
            this.cboMode.SelectedIndexChanged += new System.EventHandler(this.cboMode_SelectedIndexChanged);
            // 
            // grpParams
            // 
            this.grpParams.Controls.Add(this.tlpParams);
            this.grpParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpParams.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpParams.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.grpParams.Location = new System.Drawing.Point(261, 2);
            this.grpParams.Margin = new System.Windows.Forms.Padding(2);
            this.grpParams.Name = "grpParams";
            this.grpParams.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.grpParams.Size = new System.Drawing.Size(278, 73);
            this.grpParams.TabIndex = 1;
            this.grpParams.TabStop = false;
            this.grpParams.Text = "  照射参数  ";
            // 
            // tlpParams
            // 
            this.tlpParams.ColumnCount = 6;
            this.tlpParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tlpParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tlpParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpParams.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 21F));
            this.tlpParams.Controls.Add(this.lblPower, 0, 0);
            this.tlpParams.Controls.Add(this.numPower, 1, 0);
            this.tlpParams.Controls.Add(this.lblPowerUnit, 2, 0);
            this.tlpParams.Controls.Add(this.lblTime, 3, 0);
            this.tlpParams.Controls.Add(this.numTime, 4, 0);
            this.tlpParams.Controls.Add(this.lblTimeUnit, 5, 0);
            this.tlpParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpParams.Location = new System.Drawing.Point(8, 23);
            this.tlpParams.Margin = new System.Windows.Forms.Padding(2);
            this.tlpParams.Name = "tlpParams";
            this.tlpParams.RowCount = 1;
            this.tlpParams.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpParams.Size = new System.Drawing.Size(262, 44);
            this.tlpParams.TabIndex = 0;
            // 
            // lblPower
            // 
            this.lblPower.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPower.AutoSize = true;
            this.lblPower.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPower.Location = new System.Drawing.Point(2, 5);
            this.lblPower.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPower.Name = "lblPower";
            this.lblPower.Size = new System.Drawing.Size(20, 34);
            this.lblPower.TabIndex = 0;
            this.lblPower.Text = "功率";
            // 
            // numPower
            // 
            this.numPower.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numPower.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.numPower.Location = new System.Drawing.Point(35, 10);
            this.numPower.Margin = new System.Windows.Forms.Padding(2);
            this.numPower.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPower.Name = "numPower";
            this.numPower.Size = new System.Drawing.Size(73, 24);
            this.numPower.TabIndex = 1;
            this.numPower.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblPowerUnit
            // 
            this.lblPowerUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPowerUnit.AutoSize = true;
            this.lblPowerUnit.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPowerUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblPowerUnit.Location = new System.Drawing.Point(112, 13);
            this.lblPowerUnit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPowerUnit.Name = "lblPowerUnit";
            this.lblPowerUnit.Size = new System.Drawing.Size(17, 17);
            this.lblPowerUnit.TabIndex = 2;
            this.lblPowerUnit.Text = "%";
            // 
            // lblTime
            // 
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblTime.Location = new System.Drawing.Point(133, 5);
            this.lblTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(20, 34);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "时间";
            // 
            // numTime
            // 
            this.numTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numTime.DecimalPlaces = 1;
            this.numTime.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.numTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numTime.Location = new System.Drawing.Point(166, 10);
            this.numTime.Margin = new System.Windows.Forms.Padding(2);
            this.numTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            65536});
            this.numTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numTime.Name = "numTime";
            this.numTime.Size = new System.Drawing.Size(73, 24);
            this.numTime.TabIndex = 4;
            this.numTime.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblTimeUnit
            // 
            this.lblTimeUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimeUnit.AutoSize = true;
            this.lblTimeUnit.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblTimeUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblTimeUnit.Location = new System.Drawing.Point(243, 13);
            this.lblTimeUnit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTimeUnit.Name = "lblTimeUnit";
            this.lblTimeUnit.Size = new System.Drawing.Size(17, 17);
            this.lblTimeUnit.TabIndex = 5;
            this.lblTimeUnit.Text = "秒";
            // 
            // grpControl
            // 
            this.grpControl.Controls.Add(this.tlpControl);
            this.grpControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpControl.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpControl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.grpControl.Location = new System.Drawing.Point(2, 159);
            this.grpControl.Margin = new System.Windows.Forms.Padding(2);
            this.grpControl.Name = "grpControl";
            this.grpControl.Padding = new System.Windows.Forms.Padding(9, 6, 9, 10);
            this.grpControl.Size = new System.Drawing.Size(385, 223);
            this.grpControl.TabIndex = 3;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "  灯控操作  ";
            // 
            // tlpControl
            // 
            this.tlpControl.ColumnCount = 2;
            this.tlpControl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpControl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpControl.Controls.Add(this.btnOn, 0, 0);
            this.tlpControl.Controls.Add(this.btnOff, 1, 0);
            this.tlpControl.Controls.Add(this.btnStart, 0, 0);
            this.tlpControl.Controls.Add(this.btnStop, 1, 0);
            this.tlpControl.Controls.Add(this.lblCountdown, 0, 1);
            this.tlpControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpControl.Location = new System.Drawing.Point(9, 23);
            this.tlpControl.Margin = new System.Windows.Forms.Padding(2);
            this.tlpControl.Name = "tlpControl";
            this.tlpControl.RowCount = 2;
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpControl.Size = new System.Drawing.Size(367, 190);
            this.tlpControl.TabIndex = 0;
            // 
            // btnOn
            // 
            this.btnOn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOn.FlatAppearance.BorderSize = 0;
            this.btnOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOn.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.btnOn.ForeColor = System.Drawing.Color.White;
            this.btnOn.Location = new System.Drawing.Point(189, 6);
            this.btnOn.Margin = new System.Windows.Forms.Padding(6);
            this.btnOn.Name = "btnOn";
            this.btnOn.Size = new System.Drawing.Size(172, 107);
            this.btnOn.TabIndex = 0;
            this.btnOn.Text = "开 灯";
            this.btnOn.UseVisualStyleBackColor = false;
            this.btnOn.Click += new System.EventHandler(this.btnOn_Click);
            // 
            // btnOff
            // 
            this.btnOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOff.FlatAppearance.BorderSize = 0;
            this.btnOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOff.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.btnOff.ForeColor = System.Drawing.Color.White;
            this.btnOff.Location = new System.Drawing.Point(189, 125);
            this.btnOff.Margin = new System.Windows.Forms.Padding(6);
            this.btnOff.Name = "btnOff";
            this.btnOff.Size = new System.Drawing.Size(172, 39);
            this.btnOff.TabIndex = 1;
            this.btnOff.Text = "关 灯";
            this.btnOff.UseVisualStyleBackColor = false;
            this.btnOff.Click += new System.EventHandler(this.btnOff_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(6, 6);
            this.btnStart.Margin = new System.Windows.Forms.Padding(6);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(171, 107);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "开始照射";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Visible = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(6, 125);
            this.btnStop.Margin = new System.Windows.Forms.Padding(6);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(171, 39);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "停止";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Visible = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblCountdown
            // 
            this.lblCountdown.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCountdown.AutoSize = true;
            this.tlpControl.SetColumnSpan(this.lblCountdown, 2);
            this.lblCountdown.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.lblCountdown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.lblCountdown.Location = new System.Drawing.Point(6, 170);
            this.lblCountdown.Margin = new System.Windows.Forms.Padding(6, 0, 2, 0);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(96, 20);
            this.lblCountdown.TabIndex = 4;
            this.lblCountdown.Text = "剩余时间：--";
            this.lblCountdown.Visible = false;
            // 
            // pnlLamp
            // 
            this.pnlLamp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.pnlLamp.Controls.Add(this.lblLampState);
            this.pnlLamp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLamp.Location = new System.Drawing.Point(391, 159);
            this.pnlLamp.Margin = new System.Windows.Forms.Padding(2);
            this.pnlLamp.Name = "pnlLamp";
            this.pnlLamp.Size = new System.Drawing.Size(148, 223);
            this.pnlLamp.TabIndex = 4;
            // 
            // lblLampState
            // 
            this.lblLampState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLampState.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblLampState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(140)))), ((int)(((byte)(160)))));
            this.lblLampState.Location = new System.Drawing.Point(0, 0);
            this.lblLampState.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLampState.Name = "lblLampState";
            this.lblLampState.Size = new System.Drawing.Size(148, 223);
            this.lblLampState.TabIndex = 0;
            this.lblLampState.Text = "灯状态\r\n关闭";
            this.lblLampState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // autoTimer
            // 
            this.autoTimer.Tick += new System.EventHandler(this.autoTimer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(565, 468);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(484, 344);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UV 灯控制系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.grpConnection.ResumeLayout(false);
            this.tlpConnection.ResumeLayout(false);
            this.tlpConnection.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.tlpMid.ResumeLayout(false);
            this.grpMode.ResumeLayout(false);
            this.tlpMode.ResumeLayout(false);
            this.tlpMode.PerformLayout();
            this.grpParams.ResumeLayout(false);
            this.tlpParams.ResumeLayout(false);
            this.tlpParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).EndInit();
            this.grpControl.ResumeLayout(false);
            this.tlpControl.ResumeLayout(false);
            this.tlpControl.PerformLayout();
            this.pnlLamp.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.TableLayoutPanel tlpConnection;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cbPorts;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.TableLayoutPanel tlpMid;
        private System.Windows.Forms.GroupBox grpMode;
        private System.Windows.Forms.TableLayoutPanel tlpMode;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cboMode;
        private System.Windows.Forms.GroupBox grpParams;
        private System.Windows.Forms.TableLayoutPanel tlpParams;
        private System.Windows.Forms.Label lblPower;
        private System.Windows.Forms.NumericUpDown numPower;
        private System.Windows.Forms.Label lblPowerUnit;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.NumericUpDown numTime;
        private System.Windows.Forms.Label lblTimeUnit;
        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.TableLayoutPanel tlpControl;
        private System.Windows.Forms.Button btnOn;
        private System.Windows.Forms.Button btnOff;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Panel pnlLamp;
        private System.Windows.Forms.Label lblLampState;
        private System.Windows.Forms.Timer autoTimer;
    }
}
