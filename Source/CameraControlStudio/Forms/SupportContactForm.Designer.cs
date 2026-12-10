namespace CameraControlStudio
{
    partial class SupportContactForm
    {
        private Microsoft.Web.WebView2.WinForms.WebView2 page;

        private void InitializeComponent()
        {
            this.page = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.page)).BeginInit();
            this.SuspendLayout();
            //
            // page
            //
            this.page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.page.Name = "page";
            this.page.TabIndex = 0;
            //
            // SupportContactForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 690);
            this.Controls.Add(this.page);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(400, 440);
            this.Name = "SupportContactForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Contact support";
            ((System.ComponentModel.ISupportInitialize)(this.page)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
