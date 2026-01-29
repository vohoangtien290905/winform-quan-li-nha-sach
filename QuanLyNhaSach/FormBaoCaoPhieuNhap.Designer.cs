namespace QuanLyNhaSach
{
    partial class FormBaoCaoPhieuNhap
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
            this.rptPhieuNhap = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // rptPhieuNhap
            // 
            this.rptPhieuNhap.ActiveViewIndex = -1;
            this.rptPhieuNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rptPhieuNhap.Cursor = System.Windows.Forms.Cursors.Default;
            this.rptPhieuNhap.DisplayStatusBar = false;
            this.rptPhieuNhap.DisplayToolbar = false;
            this.rptPhieuNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptPhieuNhap.Location = new System.Drawing.Point(0, 0);
            this.rptPhieuNhap.Name = "rptPhieuNhap";
            this.rptPhieuNhap.Size = new System.Drawing.Size(963, 717);
            this.rptPhieuNhap.TabIndex = 0;
            this.rptPhieuNhap.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // FormBaoCaoPhieuNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(963, 717);
            this.Controls.Add(this.rptPhieuNhap);
            this.Name = "FormBaoCaoPhieuNhap";
            this.Text = "FormBaoCaoPhieuNhap";
            this.Load += new System.EventHandler(this.FormBaoCaoPhieuNhap_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer rptPhieuNhap;
    }
}