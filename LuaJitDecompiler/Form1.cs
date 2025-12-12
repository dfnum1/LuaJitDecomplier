using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace LuaJitDecompiler
{
    public partial class LuaJit : Form
    {
        public LuaJit()
        {
            InitializeComponent();
        }
        //-----------------------------------------------------
        void Decompiler(string file)
        {
            try
            {
                var process = new System.Diagnostics.Process();
                process.StartInfo.FileName = "luajit-decompiler-v2.exe";
                process.StartInfo.Arguments = $"\"{file}\"";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                // 在主线程显示结果
                this.Invoke((Action)(() =>
                {
                    if (!string.IsNullOrEmpty(error))
                    {
                 //       MessageBox.Show($"执行出错:\n{error}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                  //      MessageBox.Show($"执行成功:\n{output}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }));
            }
            catch (Exception ex)
            {
                this.Invoke((Action)(() =>
                {
            //    MessageBox.Show($"发生异常:\n{ex.Message}", "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));
            }
        }
        //-----------------------------------------------------
        private void INV_JIT_Click(object sender, EventArgs e)
        {
            // 获取输入路径
            string inputPath = INPUT.Text;

            // 检查输入路径是否为空
            if (string.IsNullOrWhiteSpace(inputPath))
            {
                MessageBox.Show("请输入有效的路径。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 启动任务执行外部程序
            Task.Run(() =>
            {
                if (System.IO.File.Exists(inputPath))
                    Decompiler(inputPath);
                else
                {
                    var files = Directory.GetFiles(inputPath, "*", SearchOption.AllDirectories);
                    // 设置进度条最大值和初始值
                    this.Invoke((Action)(() =>
                    {
                        progressBar1.Maximum = files.Length;
                        progressBar1.Value = 0;
                    }));
                    for (int i = 0; i < files.Length; i++)
                    {
                        Decompiler(files[i]);
                        // 更新进度条
                        this.Invoke((Action)(() =>
                        {
                            if (progressBar1.Value < progressBar1.Maximum)
                                progressBar1.Value++;
                        }));
                    }
                }
            });
        }
        //-----------------------------------------------------
        private void INPUT_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
