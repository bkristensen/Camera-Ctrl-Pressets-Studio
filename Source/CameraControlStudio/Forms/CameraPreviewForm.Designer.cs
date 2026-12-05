namespace CameraControlStudio
{
    partial class CameraPreviewForm
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.PictureBox picture;
        private System.Windows.Forms.Label message;
        private BlueButton closeButton;
        private System.Windows.Forms.Timer frameTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CameraPreviewForm));
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.picture = new System.Windows.Forms.PictureBox();
            this.message = new System.Windows.Forms.Label();
            this.closeButton = new CameraControlStudio.BlueButton();
            this.frameTimer = new System.Windows.Forms.Timer(this.components);
            this.layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.picture).BeginInit();
            this.SuspendLayout();
            //
            // layout
            //
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.picture, 0, 0);
            this.layout.Controls.Add(this.message, 0, 1);
            this.layout.Controls.Add(this.closeButton, 0, 2);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(8);
            this.layout.RowCount = 3;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            //
            // picture
            //
            this.picture.BackColor = System.Drawing.Color.Black;
            this.picture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picture.Name = "picture";
            this.picture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picture.TabStop = false;
            //
            // message
            //
            this.message.AutoSize = true;
            this.message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.message.Margin = new System.Windows.Forms.Padding(3, 8, 3, 8);
            this.message.Name = "message";
            this.message.Text = "Opening camera…";
            //
            // closeButton
            //
            this.closeButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.closeButton.AutoSize = true;
            this.closeButton.MinimumSize = new System.Drawing.Size(110, 30);
            this.closeButton.Name = "closeButton";
            this.closeButton.TabIndex = 0;
            this.closeButton.Text = "Close";
            //
            // frameTimer
            //
            this.frameTimer.Interval = 66;
            //
            // CameraPreviewForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(540, 390);
            this.Controls.Add(this.layout);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(360, 280);
            this.Name = "CameraPreviewForm";
            this.ShowInTaskbar = false;
            this.Text = "Camera preview";
            ((System.ComponentModel.ISupportInitialize)this.picture).EndInit();
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
