using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartBurnAssist
{
    public partial class Form1 : Form
    {

        private IntPtr mainWnd;
        private CancellationTokenSource cts = null;
        private Task task;

        private const int APP_MESSAGE_USER = 0x0401;
        private const int APP_MESSAGE_START_RUN = APP_MESSAGE_USER + 100;
        private const int APP_MESSAGE_START_STOP = APP_MESSAGE_USER + 101;
        private const int APP_MESSAGE_RUN_FINISHED = APP_MESSAGE_USER + 102;
        private const int APP_MESSAGE_RUN_PROGRESS = APP_MESSAGE_USER + 103;

        private DataTable dtResult = null;

        public Form1()
        {
            this.mainWnd = this.Handle;
            InitializeComponent();

            textBox1.Text = @"WB8804A /WB8804B1-G/K (1.2.1)
WB8804A (1.2.0)/WB8804B1-G/K (1.2.1)
WB7302-AX
WB8621-EH/L-G/K{102CN}
WB7102-AX{102CK}
WB8621-EH/L-CX
WB8621-EH/L-DX{102CN}";
        }

        protected override void WndProc(ref Message m)
        {
            switch((int)m.Msg)
            {
                case APP_MESSAGE_START_RUN:
                    break;
                case APP_MESSAGE_START_STOP:
                    break;
                case APP_MESSAGE_RUN_FINISHED:
                    label1.Text = "-----Finished------";
                    break;
                case APP_MESSAGE_RUN_PROGRESS:
                    int progress = (int)m.WParam;
                    progressBar1.Value = progress;
                    break;
                default:
                    base.WndProc(ref m);
                    break;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dtResult = new DataTable();
            dtResult.Columns.Add("OriginalSerial", typeof(string));
            dtResult.Columns.Add("Serial", typeof(string));
            dtResult.Columns.Add("Version", typeof(string));

            dataGridView1.DataSource = dtResult;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // start
            //RunOnline();

            TempFileTest();

            RunDownload();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // cancel
            if (cts != null)
            {
                cts.Cancel();   // Cancel 后不能退出 Task.RunOnline 中的循环
            }
        }

        private void TempFileTest()
        {
            // 创建临时文件并获取其路径
            string tempFilePath = Path.GetTempFileName();
            Console.WriteLine("临时文件已创建: " + tempFilePath);

            try
            {
                // 向临时文件中写入一些内容
                string content = "这是一个临时文件的内容。";
                File.WriteAllText(tempFilePath, content);
                Console.WriteLine("内容已写入临时文件。");

                // 读取临时文件的内容
                string readContent = File.ReadAllText(tempFilePath);
                Console.WriteLine("读取的内容: " + readContent);
            }
            finally
            {
                // 删除临时文件
                File.Delete(tempFilePath);
                Console.WriteLine("临时文件已删除。");
            }
        }


        private void RunDownload()
        {
            // 创建一个ProcessStartInfo对象来配置启动信息 
            string command_tool = @"D:\Anlogic\TD5.0.27252\bin\td_commands_prompt.exe";
            //string command_tool = @"D:\Anlogic\DL1.6\bin\download_commands_prompt.exe";
            ProcessStartInfo processStartInfo = new ProcessStartInfo(command_tool)
            {
                RedirectStandardInput = true,  // 重定向标准输入
                RedirectStandardOutput = true, // 重定向标准输出
                RedirectStandardError = true,  // 重定向标准错误
                UseShellExecute = false,       // 不使用操作系统shell启动进程
                CreateNoWindow = true         // 创建一个新窗口
            };

            // 启动进程
            Process process = new Process
            {
                StartInfo = processStartInfo
            };

            process.Start();

            var task = Task.Run(() => 
            {
                while (!process.HasExited)
                {
                    string output_line = process.StandardOutput.ReadLine();
                    if (output_line == null) break;
                    this.BeginInvoke(new Action(() =>
                    {
                        textBox1.AppendText(output_line + "\r\n");
                    }));
                }
            });

            string cmd = @"download -bit E:/2222/CPLD/CPLD-WB7263-10-V1.00-20220424/CPLD-WB7263-10-V1.00-20220424.bit -mode program_spi -v -spd 6 -sec 64 -cable 0";

            // 向cmd控制台发送命令
            //process.StandardInput.WriteLine("help");
            process.StandardInput.WriteLine(cmd);
            //process.StandardInput.WriteLine("dir"); // 列出当前目录内容
            process.StandardInput.WriteLine("exit"); // 退出cmd

            //while (!process.HasExited)
            //{
            //    string output_line = process.StandardOutput.ReadLine();
            //    if (output_line == null)
            //    {
            //        System.Threading.Thread.Sleep(100);
            //        continue;
            //    }
            //    textBox1.AppendText(output_line + "\r\n");
            //}

            // 读取输出
            //string output = process.StandardOutput.ReadToEnd();
            //Console.WriteLine(output);
            //textBox1.Text = output;
            //textBox1.AppendText(output + "\r\n");

            //process.StandardInput.WriteLine("exit"); // 退出cmd
            // 等待进程退出
            process.WaitForExit();
            process.Close();
        }

        private void Run()
        {
            cts = new CancellationTokenSource();
            task = Task.Run(() => {
                for(int i = 0; i < 100; i++)
                {
                    Thread.Sleep(500);
                    CommonLibrary.Win32Api.PostMessage(this.mainWnd, APP_MESSAGE_RUN_PROGRESS, i+1, 0);
                }

                CommonLibrary.Win32Api.PostMessage(this.mainWnd, APP_MESSAGE_RUN_FINISHED, 0, 0);
            }, cts.Token);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dtResult.Clear();

            string text = textBox1.Text.Trim();
            var lines = text.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                if (String.IsNullOrEmpty(line.Trim())) continue;
                ParseCode(line.Trim());
            }

            dataGridView1.DataSource = dtResult;
        }


        private void ParseCode(string input)
        {
            var dt = dtResult;

            string serial = input;
            serial = serial.Replace("除", "!");
            serial = Regex.Replace(serial, @"[\u4e00-\u9fa5]+", "");  // 删除中文
            // 统一版本号格式
            serial = Regex.Replace(serial, @"\(?V?(\d\.\d{1,2}(\.\d)?)\)?", "($1)", RegexOptions.IgnoreCase);
            // 末尾为 / 接版本号的，把最后的 / 去掉
            serial = Regex.Replace(serial, @"\s*/\s*(\(\d\.\d{1,2}(\.\d)?\))$", "$1");
            // 质控码 圆括号替换为花括号
            serial = Regex.Replace(serial, @"\(([A-Z0-9]+)\)", "{$1}");

            // xxx-AH/L-G 结尾的
            serial = Regex.Replace(serial, @"(?<cc>[A-Z])H/\k<cc>?L(?<tail>([^A-Z0-9]|$))", @"${cc}H{${cc}L}${tail}", RegexOptions.IgnoreCase);
            //serial = Regex.Replace(serial, @"(?<cc>[A-Z])H/\k<cc>?L(?<tail>\s*\{[A-Z0-9]+\})?$", @"${cc}H{${cc}L}${tail}", RegexOptions.IgnoreCase);
            // xxx-AH/AL-G/K 结尾的
            //serial = Regex.Replace(serial, @"(?<cc>[A-Z])H/\k<cc>?L(?<tail>\-[A-Z0-9][^/]*)?/", @"${cc}H{${cc}L}${tail}/", RegexOptions.IgnoreCase);
            //serial = Regex.Replace(serial, @"(?<cc>[A-Z])H/\k<cc>?L(?<tail>\s*\{[A-Z0-9]+\})?/", @"${cc}H{${cc}L}${tail}/", RegexOptions.IgnoreCase);

            SplitCode(input, serial);
        }

        private void SplitCode(string original_code, string code)
        {
            var dt = dtResult;
            string input = original_code;
            string serial = code;

            string version = "";  // 末尾是否有版本号
            var m = Regex.Match(serial, @"\((?<version>\d\.\d{1,2}(\.\d)?)\)$");
            if (m.Success)
            {
                version = m.Groups["version"].Value;
                serial = serial.Remove(m.Index, m.Length).Trim();
            }

            var ss = serial.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            string prev = "";
            for (int k = 0; k < ss.Length; k++)
            {
                string ver = version;
                string s0 = ss[k].Trim();
                // 看 s0 是否有版本号
                var m0 = Regex.Match(s0, @"\((?<version>\d\.\d{1,2}(\.\d)?)\)$");
                if (m0.Success)
                {
                    ver = m0.Groups["version"].Value;
                    s0 = s0.Remove(m0.Index, m0.Length).Trim();
                }

                s0 = s0.Replace(" ", "");
                if (prev != "")
                {
                    string prefix = GetCommonPrefix(prev, s0);
                    if (prefix.Length < 4 && prev.Contains("-"))
                    {
                        var sp = prev.Split('-');
                        sp[sp.Length - 1] = s0;
                        s0 = String.Join("-", sp);
                    }
                }
                prev = s0;

                // WB8621-EH/L-G/K{102CN}
                // WB8601EH{L} WB8601-FH{FL}-G WB8601-FH{FL}-G{102CN} 这种格式
                var m1 = Regex.Match(s0, @"^(?<prefix>[A-Z0-9-]+(?<cc>[A-Z]))H\{\k<cc>?L\}(?<tail>(\-[A-Z0-9][A-Z0-9-]*)?(\{[A-Z0-9]+\})?)$");
                if (m1.Success)
                {
                    string prefix = m1.Groups["prefix"].Value;
                    //string cc = m1.Groups["cc"].Value;
                    string tail = m1.Groups["tail"].Value;

                    // tail 有可能是 -GX 这样的结尾 ???
                    if (tail != "" && Regex.IsMatch(tail, @"^(?<pp>[A-Z0-9-]+)X(?<qc>\{[A-Z0-9]+\})?$"))
                    {
                        var m2 = Regex.Match(tail, @"^(?<pp>[A-Z0-9-]+)X(?<qc>\{[A-Z0-9]+\})?$");
                        string pp = m2.Groups["pp"].Value;
                        string qc = m2.Groups["qc"].Value;
                        // H
                        for (int t = 0; t <= 9; t++)
                        {
                            var dr1 = dt.NewRow();
                            dr1["OriginalSerial"] = input;
                            dr1["Serial"] = $"{prefix}H{pp}{t}{qc}";
                            dr1["Version"] = ver;
                            dt.Rows.Add(dr1);
                        }
                        // L
                        for (int t = 0; t <= 9; t++)
                        {
                            var dr1 = dt.NewRow();
                            dr1["OriginalSerial"] = input;
                            dr1["Serial"] = $"{prefix}L{pp}{t}{qc}";
                            dr1["Version"] = ver;
                            dt.Rows.Add(dr1);
                        }
                    }
                    else
                    { 
                        var dr1 = dt.NewRow();
                        dr1["OriginalSerial"] = input;
                        dr1["Serial"] = $"{prefix}H{tail}";
                        dr1["Version"] = ver;
                        dt.Rows.Add(dr1);

                        var dr2 = dt.NewRow();
                        dr2["OriginalSerial"] = input;
                        dr2["Serial"] = $"{prefix}L{tail}";
                        dr2["Version"] = ver;
                        dt.Rows.Add(dr2);
                    }
                }
                // xxx-AX(除xxx-A1)
                //else if (Regex.IsMatch(serial, @"^(?<prefix>[A-Z][A-Z0-9-]+\-[A-Z0-9]+)X(?<tail>\{[A-Z0-9]+\})?\(\!\k<prefix>(?<num>[0-9])\k<tail>?\)$"))  // 匹配 X(除...)
                else if (Regex.IsMatch(serial, @"^(?<prefix>[A-Z][A-Z0-9-]+\-[A-Z0-9]+)X\(\!\k<prefix>(?<num>[0-9])\)$"))  // 匹配 X(除...)
                {
                    var match = Regex.Match(serial, @"^(?<prefix>[A-Z0-9-]+\-[A-Z0-9]+)X\(\!\k<prefix>(?<num>[0-9])\)$");
                    string prefix = match.Groups["prefix"].Value;
                    string except = match.Groups["num"].Value;
                    for (int t = 0; t <= 9; t++)
                    {
                        if (except == t.ToString()) continue;

                        var dr1 = dt.NewRow();
                        dr1["OriginalSerial"] = input;
                        dr1["Serial"] = $"{prefix}{t}";
                        dr1["Version"] = version;
                        dt.Rows.Add(dr1);
                    }
                }
                // xxx-AX  xxx-AX{102CN}
                else if (Regex.IsMatch(s0, @"^(?<prefix>[A-Z][A-Z0-9-]+[^-]\-[A-Z0-9]+)X(?<tail>\{[A-Z0-9]+\})?$"))
                {
                    var match = Regex.Match(serial, @"^(?<prefix>[A-Z0-9-]+[^-]\-[A-Z0-9]+)X(?<tail>\{[A-Z0-9]+\})?$");
                    string prefix = match.Groups["prefix"].Value;
                    string tail = match.Groups["tail"].Value;
                    for (int t = 0; t <= 9; t++)
                    {
                        var dr1 = dt.NewRow();
                        dr1["OriginalSerial"] = input;
                        dr1["Serial"] = $"{prefix}{t}{tail}";
                        dr1["Version"] = ver;
                        dt.Rows.Add(dr1);
                    }
                }
                // 格式 SR6251-A0(B0)
                else if (Regex.IsMatch(s0, @"^(?<prefix>[A-Z][A-Z0-9-]+[^-]\-)(?<c1>[A-Z][0-9])\{(?<c2>[A-Z][0-9])\}$"))
                {
                    var match = Regex.Match(s0, @"^(?<prefix>[A-Z][A-Z0-9-]+[^-]\-)(?<c1>[A-Z][0-9])\{(?<c2>[A-Z][0-9])\}$");
                    string prefix = match.Groups["prefix"].Value;
                    string c1 = match.Groups["c1"].Value;
                    string c2 = match.Groups["c2"].Value;

                    var dr1 = dt.NewRow();
                    dr1["OriginalSerial"] = input;
                    dr1["Serial"] = $"{prefix}{c1}";
                    dr1["Version"] = version;
                    dt.Rows.Add(dr1);

                    var dr2 = dt.NewRow();
                    dr2["OriginalSerial"] = input;
                    dr2["Serial"] = $"{prefix}{c2}";
                    dr2["Version"] = version;
                    dt.Rows.Add(dr2);
                }
                else
                {
                    var dr1 = dt.NewRow();
                    dr1["OriginalSerial"] = input;
                    dr1["Serial"] = s0;
                    dr1["Version"] = ver;
                    dt.Rows.Add(dr1);
                }
            }
        }

        private string GetCommonPrefix(string str1, string str2)
        {
            int minLength = Math.Min(str1.Length, str2.Length);
            int n = 0;
            for (int i = 0; i < minLength; i++)
            {
                if (str1[i] != str2[i])
                {
                    break;
                }
                n++;
            }

            return str1.Substring(0, n);
        }


    }
}
