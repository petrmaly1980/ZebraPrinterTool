namespace ZebraPrinterTool
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnScan = new System.Windows.Forms.Button();
            this.txtNetworkCIDR = new System.Windows.Forms.TextBox();
            this.dgvPrinters = new System.Windows.Forms.DataGridView();
            this.lblIPvzor = new System.Windows.Forms.Label();
            this.lblSubnetInfo = new System.Windows.Forms.Label();
            this.txtCommandIP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTerminalCommand = new System.Windows.Forms.TextBox();
            this.btnSendCommand = new System.Windows.Forms.Button();
            this.txtTerminalResponse = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrinters)).BeginInit();
            this.SuspendLayout();
            // 
            // btnScan
            // 
            this.btnScan.Location = new System.Drawing.Point(211, 26);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(75, 23);
            this.btnScan.TabIndex = 0;
            this.btnScan.Text = "Scan";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // txtNetworkCIDR
            // 
            this.txtNetworkCIDR.Location = new System.Drawing.Point(15, 28);
            this.txtNetworkCIDR.Name = "txtNetworkCIDR";
            this.txtNetworkCIDR.Size = new System.Drawing.Size(190, 20);
            this.txtNetworkCIDR.TabIndex = 1;
            this.txtNetworkCIDR.Text = "192.168.1.0/24";
            // 
            // dgvPrinters
            // 
            this.dgvPrinters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrinters.Location = new System.Drawing.Point(15, 67);
            this.dgvPrinters.Name = "dgvPrinters";
            this.dgvPrinters.Size = new System.Drawing.Size(458, 288);
            this.dgvPrinters.TabIndex = 2;
            // 
            // lblIPvzor
            // 
            this.lblIPvzor.AutoSize = true;
            this.lblIPvzor.Location = new System.Drawing.Point(12, 9);
            this.lblIPvzor.Name = "lblIPvzor";
            this.lblIPvzor.Size = new System.Drawing.Size(120, 13);
            this.lblIPvzor.TabIndex = 3;
            this.lblIPvzor.Text = "IP vzor: 192.168.1.0/24";
            // 
            // lblSubnetInfo
            // 
            this.lblSubnetInfo.AutoSize = true;
            this.lblSubnetInfo.Location = new System.Drawing.Point(12, 51);
            this.lblSubnetInfo.Name = "lblSubnetInfo";
            this.lblSubnetInfo.Size = new System.Drawing.Size(59, 13);
            this.lblSubnetInfo.TabIndex = 4;
            this.lblSubnetInfo.Text = "SubnetInfo";
            // 
            // txtCommandIP
            // 
            this.txtCommandIP.Location = new System.Drawing.Point(548, 27);
            this.txtCommandIP.Name = "txtCommandIP";
            this.txtCommandIP.Size = new System.Drawing.Size(201, 20);
            this.txtCommandIP.TabIndex = 5;
            this.txtCommandIP.Text = "192.168.1.70";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(545, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "IP:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(475, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Command:";
            // 
            // txtTerminalCommand
            // 
            this.txtTerminalCommand.Location = new System.Drawing.Point(478, 67);
            this.txtTerminalCommand.Multiline = true;
            this.txtTerminalCommand.Name = "txtTerminalCommand";
            this.txtTerminalCommand.Size = new System.Drawing.Size(279, 288);
            this.txtTerminalCommand.TabIndex = 8;
            this.txtTerminalCommand.Text = "~HS";
            // 
            // btnSendCommand
            // 
            this.btnSendCommand.Location = new System.Drawing.Point(478, 361);
            this.btnSendCommand.Name = "btnSendCommand";
            this.btnSendCommand.Size = new System.Drawing.Size(118, 23);
            this.btnSendCommand.TabIndex = 9;
            this.btnSendCommand.Text = "SendCommand";
            this.btnSendCommand.UseVisualStyleBackColor = true;
            this.btnSendCommand.Click += new System.EventHandler(this.btnSendCommand_Click);
            // 
            // txtTerminalResponse
            // 
            this.txtTerminalResponse.Location = new System.Drawing.Point(801, 67);
            this.txtTerminalResponse.Multiline = true;
            this.txtTerminalResponse.Name = "txtTerminalResponse";
            this.txtTerminalResponse.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTerminalResponse.Size = new System.Drawing.Size(249, 288);
            this.txtTerminalResponse.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(798, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Result";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTerminalResponse);
            this.Controls.Add(this.btnSendCommand);
            this.Controls.Add(this.txtTerminalCommand);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCommandIP);
            this.Controls.Add(this.lblSubnetInfo);
            this.Controls.Add(this.lblIPvzor);
            this.Controls.Add(this.dgvPrinters);
            this.Controls.Add(this.txtNetworkCIDR);
            this.Controls.Add(this.btnScan);
            this.Name = "Form1";
            this.Text = "Zebra Tool";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrinters)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.TextBox txtNetworkCIDR;
        private System.Windows.Forms.DataGridView dgvPrinters;
        private System.Windows.Forms.Label lblIPvzor;
        private System.Windows.Forms.Label lblSubnetInfo;
        private System.Windows.Forms.TextBox txtCommandIP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTerminalCommand;
        private System.Windows.Forms.Button btnSendCommand;
        private System.Windows.Forms.TextBox txtTerminalResponse;
        private System.Windows.Forms.Label label3;
    }
}

