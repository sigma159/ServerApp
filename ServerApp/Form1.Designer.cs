namespace excel
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.btnSendRequest = new System.Windows.Forms.Button();
            this.txtRequest = new System.Windows.Forms.TextBox();
            this.txtExcelPath = new System.Windows.Forms.TextBox();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.lstLogs = new System.Windows.Forms.ListBox();
            this.lblIpInfo = new System.Windows.Forms.Label();
            this.lblRequestInfo = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(33, 81);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(75, 23);
            this.btnSelectFile.TabIndex = 0;
            this.btnSelectFile.Text = "Select File";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            // 
            // btnStartServer
            // 
            this.btnStartServer.Location = new System.Drawing.Point(33, 136);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(75, 23);
            this.btnStartServer.TabIndex = 1;
            this.btnStartServer.Text = "Start Server";
            this.btnStartServer.UseVisualStyleBackColor = true;
            // 
            // btnSendRequest
            // 
            this.btnSendRequest.Location = new System.Drawing.Point(663, 150);
            this.btnSendRequest.Name = "btnSendRequest";
            this.btnSendRequest.Size = new System.Drawing.Size(75, 23);
            this.btnSendRequest.TabIndex = 2;
            this.btnSendRequest.Text = "Запит";
            this.btnSendRequest.UseVisualStyleBackColor = true;
            // 
            // txtRequest
            // 
            this.txtRequest.Location = new System.Drawing.Point(650, 29);
            this.txtRequest.Name = "txtRequest";
            this.txtRequest.Size = new System.Drawing.Size(100, 20);
            this.txtRequest.TabIndex = 3;
            // 
            // txtExcelPath
            // 
            this.txtExcelPath.Location = new System.Drawing.Point(33, 25);
            this.txtExcelPath.Name = "txtExcelPath";
            this.txtExcelPath.Size = new System.Drawing.Size(100, 20);
            this.txtExcelPath.TabIndex = 4;
            // 
            // txtIp
            // 
            this.txtIp.Location = new System.Drawing.Point(650, 100);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(100, 20);
            this.txtIp.TabIndex = 5;
            // 
            // lstLogs
            // 
            this.lstLogs.FormattingEnabled = true;
            this.lstLogs.Location = new System.Drawing.Point(33, 196);
            this.lstLogs.Name = "lstLogs";
            this.lstLogs.Size = new System.Drawing.Size(312, 238);
            this.lstLogs.TabIndex = 6;
            // 
            // lblIpInfo
            // 
            this.lblIpInfo.AllowDrop = true;
            this.lblIpInfo.AutoSize = true;
            this.lblIpInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblIpInfo.Location = new System.Drawing.Point(614, 64);
            this.lblIpInfo.Name = "lblIpInfo";
            this.lblIpInfo.Size = new System.Drawing.Size(240, 17);
            this.lblIpInfo.TabIndex = 7;
            this.lblIpInfo.Text = "Адреса комп\'ютера (localhost):";
            // 
            // lblRequestInfo
            // 
            this.lblRequestInfo.AutoSize = true;
            this.lblRequestInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRequestInfo.Location = new System.Drawing.Point(647, 9);
            this.lblRequestInfo.Name = "lblRequestInfo";
            this.lblRequestInfo.Size = new System.Drawing.Size(168, 17);
            this.lblRequestInfo.TabIndex = 8;
            this.lblRequestInfo.Text = "Товари (через кому):";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResult.Location = new System.Drawing.Point(633, 196);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(195, 17);
            this.lblResult.TabIndex = 9;
            this.lblResult.Text = "Результат відповіді буде тут";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1527, 844);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblRequestInfo);
            this.Controls.Add(this.lblIpInfo);
            this.Controls.Add(this.lstLogs);
            this.Controls.Add(this.txtIp);
            this.Controls.Add(this.txtExcelPath);
            this.Controls.Add(this.txtRequest);
            this.Controls.Add(this.btnSendRequest);
            this.Controls.Add(this.btnStartServer);
            this.Controls.Add(this.btnSelectFile);
            this.Name = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.Button btnSendRequest;
        private System.Windows.Forms.TextBox txtRequest;
        private System.Windows.Forms.TextBox txtExcelPath;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.ListBox lstLogs;
        private System.Windows.Forms.Label lblIpInfo;
        private System.Windows.Forms.Label lblRequestInfo;
        private System.Windows.Forms.Label lblResult;
    }
}

