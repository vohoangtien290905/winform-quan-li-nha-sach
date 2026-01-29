namespace QuanLyNhaSach
{
    partial class FormBaoCaoTonKho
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
            this.rptTonKho = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // rptTonKho
            // 
            this.rptTonKho.ActiveViewIndex = -1;
            this.rptTonKho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rptTonKho.Cursor = System.Windows.Forms.Cursors.Default;
            this.rptTonKho.DisplayStatusBar = false;
            this.rptTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptTonKho.Location = new System.Drawing.Point(0, 0);
            this.rptTonKho.Name = "rptTonKho";
            this.rptTonKho.ShowZoomButton = false;
            this.rptTonKho.Size = new System.Drawing.Size(1044, 726);
            this.rptTonKho.TabIndex = 0;
            this.rptTonKho.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // FormBaoCaoTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 726);
            this.Controls.Add(this.rptTonKho);
            this.Name = "FormBaoCaoTonKho";
            this.Text = "FormBaoCaoTonKho";
            this.Load += new System.EventHandler(this.FormBaoCaoTonKho_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer rptTonKho;
    }
}