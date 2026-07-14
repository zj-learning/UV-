using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private SerialPort _serialPort;
        private bool _isHandshaked = false;
        private bool _isLampOn = false;
        private DateTime _autoEndTime;

        /// <summary>两条指令之间的间隔；最后一条开灯指令不再等待，避免体感延迟。</summary>
        private const int CmdDelayMs = 80;

        /// <summary>
        /// 读温应答固定帧（与发送命令对称）：
        /// A5 5A C0 | T1 T2 T3 T4
        /// 总长 7 字节；Ti 为 CH1~CH4 温度（℃），范围 0~90，0x5A 表示真·90℃。
        /// </summary>
        private const int TempFrameLen = 7;
        private const byte TempFunc = 0xC0;

        private readonly object _portLock = new object();
        private readonly object _rxLock = new object();
        private readonly List<byte> _rxBuffer = new List<byte>(256);
        private bool _cmdBusy;
        private System.Windows.Forms.Timer _tempTimer;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPortNames();
            cboMode.SelectedIndex = 0;
            autoTimer.Interval = 100;

            _tempTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _tempTimer.Tick += tempTimer_Tick;

            UpdateModeUi();
            SetLampState(false);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            autoTimer.Stop();
            _tempTimer?.Stop();
            if (_serialPort != null && _serialPort.IsOpen)
            {
                try
                {
                    if (_isHandshaked && _isLampOn)
                        SendOff();
                    _serialPort.Close();
                }
                catch { }
            }
        }

        #region 串口连接

        private void LoadPortNames()
        {
            string selected = cbPorts.SelectedItem?.ToString();
            cbPorts.Items.Clear();
            cbPorts.Items.AddRange(SerialPort.GetPortNames());

            if (cbPorts.Items.Count > 0)
            {
                int idx = selected != null ? cbPorts.Items.IndexOf(selected) : -1;
                cbPorts.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPortNames();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    Disconnect();
                    return;
                }

                if (cbPorts.SelectedItem == null)
                {
                    MessageBox.Show("请先选择串口。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ClearRxBuffer();

                _serialPort = new SerialPort(cbPorts.SelectedItem.ToString(), 9600, Parity.None, 8, StopBits.One);
                _serialPort.DtrEnable = true;
                _serialPort.RtsEnable = true;
                _serialPort.ReceivedBytesThreshold = 1;
                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.Open();

                _serialPort.Write("FUTANSI");
                lblStatus.Text = "状态：正在握手...";
                lblStatus.ForeColor = Color.FromArgb(180, 120, 20);
                btnConnect.Text = "断开";
                btnConnect.BackColor = Color.FromArgb(120, 140, 160);
            }
            catch (Exception ex)
            {
                MessageBox.Show("连接失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Disconnect()
        {
            autoTimer.Stop();
            _tempTimer?.Stop();
            try
            {
                if (_isHandshaked && _isLampOn)
                    SendOff();
            }
            catch { }

            if (_serialPort != null)
            {
                try
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    if (_serialPort.IsOpen) _serialPort.Close();
                    _serialPort.Dispose();
                }
                catch { }
                _serialPort = null;
            }

            _isHandshaked = false;
            _cmdBusy = false;
            ClearRxBuffer();
            SetLampState(false);
            btnConnect.Text = "连接";
            btnConnect.BackColor = Color.FromArgb(0, 150, 136);
            lblStatus.Text = "状态：未连接";
            lblStatus.ForeColor = Color.FromArgb(160, 80, 40);
            lblTemp.Text = "CH1 温度：--";
            lblCountdown.Text = "剩余时间：--";
        }

        private void ClearRxBuffer()
        {
            lock (_rxLock) { _rxBuffer.Clear(); }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_serialPort == null || !_serialPort.IsOpen) return;

            byte[] chunk;
            try
            {
                lock (_portLock)
                {
                    int n = _serialPort.BytesToRead;
                    if (n <= 0) return;
                    chunk = new byte[n];
                    _serialPort.Read(chunk, 0, n);
                }
            }
            catch
            {
                return;
            }

            lock (_rxLock)
            {
                _rxBuffer.AddRange(chunk);
                // 防止异常情况下缓冲无限增长
                if (_rxBuffer.Count > 4096)
                    _rxBuffer.RemoveRange(0, _rxBuffer.Count - 512);
            }

            try
            {
                BeginInvoke(new Action(ProcessRxBuffer));
            }
            catch { }
        }

        /// <summary>从流式缓冲中拆出完整帧并处理（粘包/断包在此消化）。</summary>
        private void ProcessRxBuffer()
        {
            if (IsDisposed) return;

            TryConsumeHandshake();
            TryConsumeTempFrames();
        }

        private void TryConsumeHandshake()
        {
            if (_isHandshaked) return;

            byte[] snapshot;
            lock (_rxLock)
            {
                if (_rxBuffer.Count == 0) return;
                snapshot = _rxBuffer.ToArray();
            }

            string text = Encoding.ASCII.GetString(snapshot);
            int okAt = text.IndexOf("OK", StringComparison.Ordinal);
            if (okAt < 0) return;

            // 消费掉 "OK" 及其之前的字节
            lock (_rxLock)
            {
                int remove = Math.Min(okAt + 2, _rxBuffer.Count);
                _rxBuffer.RemoveRange(0, remove);
            }

            OnHandshaked();
        }

        private void OnHandshaked()
        {
            if (_isHandshaked) return;

            _isHandshaked = true;
            lblStatus.Text = "状态：已连接且解锁";
            lblStatus.ForeColor = Color.FromArgb(46, 125, 50);

            if (_tempTimer != null && !_tempTimer.Enabled)
            {
                RequestTemperature();
                _tempTimer.Start();
            }
        }

        private void tempTimer_Tick(object sender, EventArgs e)
        {
            RequestTemperature();
        }

        /// <summary>每秒发送读温请求；应答由流式缓冲组帧后解析。</summary>
        private void RequestTemperature()
        {
            if (_serialPort == null || !_serialPort.IsOpen || !_isHandshaked || _cmdBusy)
                return;

            try
            {
                lock (_portLock)
                {
                    // 发新请求前丢掉未完成的半包，避免与上一轮粘在一起
                    // （完整未处理帧仍可由下次 DataReceived 带来的新数据触发解析；
                    //  这里只清应用层缓冲，保证请求-应答一一对应）
                    lock (_rxLock) { _rxBuffer.Clear(); }

                    if (_serialPort.BytesToRead > 0)
                        _serialPort.DiscardInBuffer();

                    _serialPort.Write(new byte[] { 0xA5, 0x5A, TempFunc }, 0, 3);
                    try { _serialPort.BaseStream.Flush(); } catch { }
                }
            }
            catch { }
        }

        /// <summary>
        /// 在流式缓冲中查找完整读温帧：A5 5A C0 T1 T2 T3 T4。
        /// 本地回显的 A5 5A C0（后面不是合法温度）会被校验拒绝并滑窗跳过。
        /// 载荷中的 0x5A 表示 90℃，不会被当成帧头丢掉。
        /// </summary>
        private void TryConsumeTempFrames()
        {
            int? ch1 = null;

            lock (_rxLock)
            {
                while (true)
                {
                    int sync = FindTempSync(_rxBuffer);
                    if (sync < 0)
                    {
                        // 没有帧头：只保留可能构成半个帧头的尾部 2 字节
                        if (_rxBuffer.Count > 2)
                            _rxBuffer.RemoveRange(0, _rxBuffer.Count - 2);
                        break;
                    }

                    // 帧头之前的噪声丢掉
                    if (sync > 0)
                        _rxBuffer.RemoveRange(0, sync);

                    // 断包：帧未收齐，等后续字节
                    if (_rxBuffer.Count < TempFrameLen)
                        break;

                    // 已对齐到 A5 5A C0，取 T1~T4
                    byte t1 = _rxBuffer[3];
                    byte t2 = _rxBuffer[4];
                    byte t3 = _rxBuffer[5];
                    byte t4 = _rxBuffer[6];

                    if (IsValidTempByte(t1) && IsValidTempByte(t2)
                        && IsValidTempByte(t3) && IsValidTempByte(t4))
                    {
                        ch1 = t1; // 含 0x5A=90℃，合法
                        _rxBuffer.RemoveRange(0, TempFrameLen);
                        break;
                    }

                    // 伪同步（常见于命令回显 A5 5A C0 后紧跟下一帧头）：
                    // 丢掉首字节 A5，继续滑窗寻找下一个 A5 5A C0
                    _rxBuffer.RemoveAt(0);
                }
            }

            if (ch1 == null) return;
            lblTemp.Text = $"CH1 温度：{ch1.Value}°C";
        }

        /// <summary>在缓冲中找 A5 5A C0 的起始下标；找不到返回 -1。</summary>
        private static int FindTempSync(List<byte> buf)
        {
            for (int i = 0; i <= buf.Count - 3; i++)
            {
                if (buf[i] == 0xA5 && buf[i + 1] == 0x5A && buf[i + 2] == TempFunc)
                    return i;
            }
            return -1;
        }

        /// <summary>协议温度范围 0~90（0x00~0x5A）。</summary>
        private static bool IsValidTempByte(byte b) => b <= 0x5A;

        private bool EnsureReady()
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                MessageBox.Show("请先连接串口。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (!_isHandshaked)
            {
                MessageBox.Show("设备尚未握手成功，请稍候再试。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void SendBytes(params byte[] data)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
                throw new InvalidOperationException("串口未打开。");
            lock (_portLock)
            {
                _serialPort.Write(data, 0, data.Length);
                try { _serialPort.BaseStream.Flush(); } catch { }
            }
        }

        /// <summary>发送指令。waitAfter=true 时等待设备处理，便于后续再发下一条。</summary>
        private void SendCommand(bool waitAfter, params byte[] data)
        {
            _cmdBusy = true;
            try
            {
                SendBytes(data);
                if (waitAfter)
                    Thread.Sleep(CmdDelayMs);
            }
            finally
            {
                _cmdBusy = false;
            }
        }

        private void SendCommand(params byte[] data)
        {
            SendCommand(true, data);
        }

        #endregion

        #region 模式切换

        private bool IsAutoMode => cboMode.SelectedItem?.ToString() == "自动模式";

        private void cboMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isHandshaked && _isLampOn)
            {
                try { SendOff(); } catch { }
                SetLampState(false);
            }
            autoTimer.Stop();
            lblCountdown.Text = "剩余时间：--";
            UpdateModeUi();
        }

        private void UpdateModeUi()
        {
            bool auto = IsAutoMode;

            lblTime.Visible = auto;
            numTime.Visible = auto;
            lblTimeUnit.Visible = auto;

            btnOn.Visible = !auto;
            btnOff.Visible = !auto;
            btnStart.Visible = auto;
            btnStop.Visible = auto;
            lblCountdown.Visible = auto;

            grpControl.Text = auto ? "  自动照射  " : "  手动开关  ";
        }

        #endregion

        #region 手动模式

        private void btnOn_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;

            try
            {
                byte power = (byte)numPower.Value;
                SendCommand(0xA5, 0x1A, power);
                SendCommand(false, 0xA5, 0x5A, 0x11);
                SetLampState(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"开灯失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOff_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;

            try
            {
                SendOff();
                SetLampState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"关灯失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SendOff()
        {
            SendCommand(false, 0xA5, 0x5A, 0x10);
        }

        #endregion

        #region 自动模式

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;

            byte power = (byte)numPower.Value;
            double seconds = (double)numTime.Value;
            if (seconds < 0.1 || seconds > 999.9)
            {
                MessageBox.Show("自动时间范围应为 0.1～999.9 秒。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ushort timeRaw = (ushort)Math.Round(seconds * 10.0);

            try
            {
                btnStart.Enabled = false;
                numPower.Enabled = false;
                numTime.Enabled = false;
                cboMode.Enabled = false;
                lblCountdown.Text = "剩余时间：启动中...";

                if (_isLampOn)
                    SendCommand(0xA5, 0x5A, 0x10);

                SendCommand(0xA5, 0x1B, power);
                SendCommand(0xA5, 0x1D, (byte)(timeRaw >> 8), (byte)(timeRaw & 0xFF));
                SendCommand(false, 0xA5, 0x5A, 0x11);

                SetLampState(true);
                _autoEndTime = DateTime.Now.AddSeconds(seconds);
                UpdateCountdownLabel();
                autoTimer.Start();
            }
            catch (Exception ex)
            {
                UnlockAutoControls();
                lblCountdown.Text = "剩余时间：--";
                MessageBox.Show($"启动失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;

            try
            {
                autoTimer.Stop();
                SendOff();
                SetLampState(false);
                lblCountdown.Text = "剩余时间：已停止";
                UnlockAutoControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"停止失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void autoTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan remain = _autoEndTime - DateTime.Now;
            if (remain.TotalMilliseconds <= 0)
            {
                autoTimer.Stop();
                try
                {
                    if (_serialPort != null && _serialPort.IsOpen && _isHandshaked)
                        SendOff();
                }
                catch { }
                SetLampState(false);
                lblCountdown.Text = "剩余时间：已完成";
                UnlockAutoControls();
                return;
            }
            UpdateCountdownLabel();
        }

        private void UpdateCountdownLabel()
        {
            TimeSpan remain = _autoEndTime - DateTime.Now;
            if (remain.TotalMilliseconds < 0) remain = TimeSpan.Zero;
            lblCountdown.Text = $"剩余时间：{remain.TotalSeconds:0.0} 秒";
        }

        private void UnlockAutoControls()
        {
            btnStart.Enabled = true;
            numPower.Enabled = true;
            numTime.Enabled = true;
            cboMode.Enabled = true;
        }

        #endregion

        #region 灯状态显示

        private void SetLampState(bool on)
        {
            _isLampOn = on;
            if (on)
            {
                pnlLamp.BackColor = Color.FromArgb(255, 243, 180);
                lblLampState.ForeColor = Color.FromArgb(180, 120, 0);
                lblLampState.Text = "灯状态\r\n照射中";
            }
            else
            {
                pnlLamp.BackColor = Color.FromArgb(236, 242, 248);
                lblLampState.ForeColor = Color.FromArgb(120, 140, 160);
                lblLampState.Text = "灯状态\r\n关闭";
            }
        }

        #endregion
    }
}
