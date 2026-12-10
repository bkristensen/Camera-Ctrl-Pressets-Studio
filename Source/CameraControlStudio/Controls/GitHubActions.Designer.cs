using System.Drawing;
using System.Windows.Forms;

namespace CameraControlStudio
{
    partial class GitHubActions
    {
        private TableLayoutPanel actions;
        private Button reportIssue;
        private Button requestFeature;
        private Button savePackage;
        private LinkLabel reportIssueLink;
        private LinkLabel requestFeatureLink;
        private LinkLabel savePackageLink;
        private LinkLabel repository;
        private LinkLabel storeLink;
        private LinkLabel contactSupport;
        private LinkLabel discussions;
        private Label reviewNote;
        private SaveFileDialog packageDialog;
        private OpenFileDialog attachDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                packageDialog?.Dispose();
                attachDialog?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.actions = new System.Windows.Forms.TableLayoutPanel();
            this.reportIssue = new System.Windows.Forms.Button();
            this.requestFeature = new System.Windows.Forms.Button();
            this.savePackage = new System.Windows.Forms.Button();
            this.reportIssueLink = new System.Windows.Forms.LinkLabel();
            this.requestFeatureLink = new System.Windows.Forms.LinkLabel();
            this.savePackageLink = new System.Windows.Forms.LinkLabel();
            this.repository = new System.Windows.Forms.LinkLabel();
            this.storeLink = new System.Windows.Forms.LinkLabel();
            this.contactSupport = new System.Windows.Forms.LinkLabel();
            this.discussions = new System.Windows.Forms.LinkLabel();
            this.reviewNote = new System.Windows.Forms.Label();
            this.packageDialog = new System.Windows.Forms.SaveFileDialog();
            this.attachDialog = new System.Windows.Forms.OpenFileDialog();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // actions
            // 
            this.actions.AutoSize = true;
            this.actions.ColumnCount = 1;
            this.actions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actions.Controls.Add(this.reportIssue, 0, 0);
            this.actions.Controls.Add(this.requestFeature, 0, 1);
            this.actions.Controls.Add(this.savePackage, 0, 2);
            this.actions.Controls.Add(this.reportIssueLink, 0, 3);
            this.actions.Controls.Add(this.requestFeatureLink, 0, 4);
            this.actions.Controls.Add(this.savePackageLink, 0, 5);
            this.actions.Controls.Add(this.repository, 0, 6);
            this.actions.Controls.Add(this.storeLink, 0, 7);
            this.actions.Controls.Add(this.contactSupport, 0, 8);
            this.actions.Controls.Add(this.discussions, 0, 9);
            this.actions.Controls.Add(this.reviewNote, 0, 10);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(0, 0);
            this.actions.Name = "actions";
            this.actions.RowCount = 11;
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actions.Size = new System.Drawing.Size(295, 266);
            this.actions.TabIndex = 0;
            // 
            // reportIssue
            // 
            this.reportIssue.AutoSize = true;
            this.reportIssue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reportIssue.Location = new System.Drawing.Point(3, 3);
            this.reportIssue.MinimumSize = new System.Drawing.Size(0, 30);
            this.reportIssue.Name = "reportIssue";
            this.reportIssue.Size = new System.Drawing.Size(289, 32);
            this.reportIssue.TabIndex = 0;
            this.reportIssue.Text = "Report an issue";
            this.reportIssue.UseVisualStyleBackColor = false;
            // 
            // requestFeature
            // 
            this.requestFeature.AutoSize = true;
            this.requestFeature.Dock = System.Windows.Forms.DockStyle.Fill;
            this.requestFeature.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.requestFeature.Location = new System.Drawing.Point(3, 41);
            this.requestFeature.MinimumSize = new System.Drawing.Size(0, 30);
            this.requestFeature.Name = "requestFeature";
            this.requestFeature.Size = new System.Drawing.Size(289, 32);
            this.requestFeature.TabIndex = 1;
            this.requestFeature.Text = "Request a new feature";
            this.requestFeature.UseVisualStyleBackColor = false;
            // 
            // savePackage
            // 
            this.savePackage.AutoSize = true;
            this.savePackage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.savePackage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.savePackage.Location = new System.Drawing.Point(3, 79);
            this.savePackage.MinimumSize = new System.Drawing.Size(0, 30);
            this.savePackage.Name = "savePackage";
            this.savePackage.Size = new System.Drawing.Size(289, 35);
            this.savePackage.TabIndex = 2;
            this.savePackage.Text = "Save support ZIP";
            this.savePackage.UseVisualStyleBackColor = false;
            //
            // reportIssueLink
            //
            this.reportIssueLink.ActiveLinkColor = System.Drawing.Color.White;
            this.reportIssueLink.AutoSize = true;
            this.reportIssueLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.reportIssueLink.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reportIssueLink.Name = "reportIssueLink";
            this.reportIssueLink.TabIndex = 3;
            this.reportIssueLink.TabStop = true;
            this.reportIssueLink.Text = "Report an issue";
            this.reportIssueLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            this.reportIssueLink.Visible = false;
            //
            // requestFeatureLink
            //
            this.requestFeatureLink.ActiveLinkColor = System.Drawing.Color.White;
            this.requestFeatureLink.AutoSize = true;
            this.requestFeatureLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.requestFeatureLink.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.requestFeatureLink.Name = "requestFeatureLink";
            this.requestFeatureLink.TabIndex = 4;
            this.requestFeatureLink.TabStop = true;
            this.requestFeatureLink.Text = "Request a new feature";
            this.requestFeatureLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            this.requestFeatureLink.Visible = false;
            //
            // savePackageLink
            //
            this.savePackageLink.ActiveLinkColor = System.Drawing.Color.White;
            this.savePackageLink.AutoSize = true;
            this.savePackageLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.savePackageLink.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.savePackageLink.Name = "savePackageLink";
            this.savePackageLink.TabIndex = 5;
            this.savePackageLink.TabStop = true;
            this.savePackageLink.Text = "Save support ZIP";
            this.savePackageLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            this.savePackageLink.Visible = false;
            // 
            // repository
            // 
            this.repository.ActiveLinkColor = System.Drawing.Color.White;
            this.repository.AutoSize = true;
            this.repository.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.repository.Location = new System.Drawing.Point(3, 119);
            this.repository.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.repository.Name = "repository";
            this.repository.Size = new System.Drawing.Size(127, 20);
            this.repository.TabIndex = 6;
            this.repository.TabStop = true;
            this.repository.Text = "Product overview";
            this.repository.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            // 
            // storeLink
            // 
            this.storeLink.ActiveLinkColor = System.Drawing.Color.White;
            this.storeLink.AutoSize = true;
            this.storeLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.storeLink.Location = new System.Drawing.Point(3, 143);
            this.storeLink.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.storeLink.Name = "storeLink";
            this.storeLink.Size = new System.Drawing.Size(162, 20);
            this.storeLink.TabIndex = 7;
            this.storeLink.TabStop = true;
            this.storeLink.Text = "Now in Microsoft Store";
            this.storeLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            //
            // contactSupport
            //
            this.contactSupport.ActiveLinkColor = System.Drawing.Color.White;
            this.contactSupport.AutoSize = true;
            this.contactSupport.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.contactSupport.Location = new System.Drawing.Point(3, 167);
            this.contactSupport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.contactSupport.Name = "contactSupport";
            this.contactSupport.Size = new System.Drawing.Size(120, 20);
            this.contactSupport.TabIndex = 8;
            this.contactSupport.TabStop = true;
            this.contactSupport.Text = "Contact support";
            this.contactSupport.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            // 
            // discussions
            // 
            this.discussions.ActiveLinkColor = System.Drawing.Color.White;
            this.discussions.AutoSize = true;
            this.discussions.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.discussions.Location = new System.Drawing.Point(3, 191);
            this.discussions.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.discussions.Name = "discussions";
            this.discussions.Size = new System.Drawing.Size(182, 20);
            this.discussions.TabIndex = 9;
            this.discussions.TabStop = true;
            this.discussions.Text = "Join the project discussion";
            this.discussions.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            // 
            // reviewNote
            // 
            this.reviewNote.AutoSize = true;
            this.reviewNote.Location = new System.Drawing.Point(3, 217);
            this.reviewNote.Margin = new System.Windows.Forms.Padding(3, 4, 3, 8);
            this.reviewNote.Name = "reviewNote";
            this.reviewNote.Size = new System.Drawing.Size(278, 40);
            this.reviewNote.TabIndex = 10;
            this.reviewNote.Text = "Review the screenshot, settings and logs before sharing the ZIP.";
            // 
            // packageDialog
            // 
            this.packageDialog.DefaultExt = "zip";
            this.packageDialog.Filter = "ZIP (*.zip)|*.zip";
            this.packageDialog.RestoreDirectory = true;
            //
            // attachDialog
            //
            this.attachDialog.DefaultExt = "zip";
            this.attachDialog.Filter = "ZIP (*.zip)|*.zip";
            this.attachDialog.RestoreDirectory = true;
            // 
            // GitHubActions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.Controls.Add(this.actions);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "GitHubActions";
            this.Size = new System.Drawing.Size(295, 266);
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
