namespace inventory_Mangement_System
{
    partial class generrate_bill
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
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.reportClientDocumentWrapper1 = new CrystalDecisions.ReportAppServer.ReportClientDocumentWrapper();
            this.reportClientDocumentWrapper2 = new CrystalDecisions.ReportAppServer.ReportClientDocumentWrapper();
            this.SuspendLayout();
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.Size = new System.Drawing.Size(1255, 460);
            this.crystalReportViewer1.TabIndex = 0;
            // 
            // reportClientDocumentWrapper1
            // 
            this.reportClientDocumentWrapper1.DocumentUri = "";
            this.reportClientDocumentWrapper1.ReportAppServer = null;
            this.reportClientDocumentWrapper1.UriIsUserEditable = true;
            // 
            // reportClientDocumentWrapper2
            // 
            this.reportClientDocumentWrapper2.DocumentUri = "";
            this.reportClientDocumentWrapper2.ReportAppServer = null;
            this.reportClientDocumentWrapper2.UriIsUserEditable = true;
            // 
            // generrate_bill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1255, 460);
            this.Controls.Add(this.crystalReportViewer1);
            this.Name = "generrate_bill";
            this.Text = "generrate_bill";
            this.Load += new System.EventHandler(this.generrate_bill_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private CrystalDecisions.ReportAppServer.ReportClientDocumentWrapper reportClientDocumentWrapper1;
        private CrystalDecisions.ReportAppServer.ReportClientDocumentWrapper reportClientDocumentWrapper2;
    }
}