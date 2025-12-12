namespace LuaJitDecompiler
{
    partial class LuaJit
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
            this.INPUT = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.INV_JIT = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.SuspendLayout();
            // 
            // INPUT
            // 
            this.INPUT.Location = new System.Drawing.Point(44, 47);
            this.INPUT.Name = "INPUT";
            this.INPUT.Size = new System.Drawing.Size(459, 21);
            this.INPUT.TabIndex = 0;
            this.INPUT.TextChanged += new System.EventHandler(this.INPUT_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "输入目录或文件";
            // 
            // INV_JIT
            // 
            this.INV_JIT.Location = new System.Drawing.Point(509, 47);
            this.INV_JIT.Name = "INV_JIT";
            this.INV_JIT.Size = new System.Drawing.Size(75, 23);
            this.INV_JIT.TabIndex = 2;
            this.INV_JIT.Text = "反编译";
            this.INV_JIT.UseVisualStyleBackColor = true;
            this.INV_JIT.Click += new System.EventHandler(this.INV_JIT_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(15, 85);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(569, 10);
            this.progressBar1.TabIndex = 3;
            // 
            // LuaJit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 107);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.INV_JIT);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.INPUT);
            this.Name = "LuaJit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lua反编译";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox INPUT;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button INV_JIT;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}

