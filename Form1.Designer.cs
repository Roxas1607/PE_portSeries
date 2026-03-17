namespace Pe_portSeries
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtReception = new TextBox();
            cbPorts = new ComboBox();
            btnStart = new Button();
            panelBrowser = new Panel();
            SuspendLayout();
            // 
            // txtReception
            // 
            txtReception.Location = new Point(12, 103);
            txtReception.Name = "txtReception";
            txtReception.Size = new Size(230, 27);
            txtReception.TabIndex = 1;
            // 
            // cbPorts
            // 
            cbPorts.FormattingEnabled = true;
            cbPorts.Location = new Point(12, 46);
            cbPorts.Name = "cbPorts";
            cbPorts.Size = new Size(151, 28);
            cbPorts.TabIndex = 2;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 14);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 26);
            btnStart.TabIndex = 4;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // panelBrowser
            // 
            panelBrowser.Dock = DockStyle.Right;
            panelBrowser.Location = new Point(329, 0);
            panelBrowser.Name = "panelBrowser";
            panelBrowser.Size = new Size(471, 450);
            panelBrowser.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStart);
            Controls.Add(txtReception);
            Controls.Add(cbPorts);
            Controls.Add(panelBrowser);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtReception;
        private ComboBox cbPorts;
        private Button btnStart;
        private Panel panelBrowser;
    }
}
