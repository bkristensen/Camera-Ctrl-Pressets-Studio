namespace ZoomShareTest
{
    partial class ShareTestForm
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.Label clientIdLabel;
        private System.Windows.Forms.TextBox clientIdBox;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button forgetLoginButton;
        private System.Windows.Forms.Label tokenLabel;
        private System.Windows.Forms.TextBox tokenBox;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.Label connectionLabel;
        private System.Windows.Forms.Label screenLabel;
        private System.Windows.Forms.ComboBox screenBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.CheckBox soundBox;
        private System.Windows.Forms.CheckBox optimizeBox;
        private System.Windows.Forms.ComboBox audioModeBox;
        private System.Windows.Forms.Label audioModeLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Button statusButton;
        private System.Windows.Forms.Label logLabel;
        private System.Windows.Forms.TextBox logBox;
        private System.Windows.Forms.Timer eventTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            clientIdLabel = new System.Windows.Forms.Label();
            clientIdBox = new System.Windows.Forms.TextBox();
            loginButton = new System.Windows.Forms.Button();
            forgetLoginButton = new System.Windows.Forms.Button();
            tokenLabel = new System.Windows.Forms.Label();
            tokenBox = new System.Windows.Forms.TextBox();
            connectButton = new System.Windows.Forms.Button();
            connectionLabel = new System.Windows.Forms.Label();
            screenLabel = new System.Windows.Forms.Label();
            screenBox = new System.Windows.Forms.ComboBox();
            refreshButton = new System.Windows.Forms.Button();
            soundBox = new System.Windows.Forms.CheckBox();
            optimizeBox = new System.Windows.Forms.CheckBox();
            audioModeBox = new System.Windows.Forms.ComboBox();
            audioModeLabel = new System.Windows.Forms.Label();
            startButton = new System.Windows.Forms.Button();
            stopButton = new System.Windows.Forms.Button();
            pauseButton = new System.Windows.Forms.Button();
            statusButton = new System.Windows.Forms.Button();
            logLabel = new System.Windows.Forms.Label();
            logBox = new System.Windows.Forms.TextBox();
            eventTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();

            clientIdLabel.AutoSize = true;
            clientIdLabel.Location = new System.Drawing.Point(12, 14);
            clientIdLabel.Name = "clientIdLabel";
            clientIdLabel.Text = "Public Client ID fra Zoom Marketplace";
            clientIdLabel.TabIndex = 0;
            clientIdBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            clientIdBox.Location = new System.Drawing.Point(15, 33);
            clientIdBox.MaxLength = 256;
            clientIdBox.Name = "clientIdBox";
            clientIdBox.Size = new System.Drawing.Size(413, 20);
            clientIdBox.TabIndex = 1;
            loginButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            loginButton.Location = new System.Drawing.Point(437, 31);
            loginButton.Name = "loginButton";
            loginButton.Size = new System.Drawing.Size(135, 24);
            loginButton.Text = "Log ind med Zoom";
            loginButton.TabIndex = 2;
            loginButton.UseVisualStyleBackColor = true;
            forgetLoginButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            forgetLoginButton.Enabled = false;
            forgetLoginButton.Location = new System.Drawing.Point(578, 31);
            forgetLoginButton.Name = "forgetLoginButton";
            forgetLoginButton.Size = new System.Drawing.Size(107, 24);
            forgetLoginButton.Text = "Glem login";
            forgetLoginButton.TabIndex = 3;
            forgetLoginButton.UseVisualStyleBackColor = true;

            tokenLabel.AutoSize = true;
            tokenLabel.Location = new System.Drawing.Point(12, 65);
            tokenLabel.Name = "tokenLabel";
            tokenLabel.Text = "Manuelt OAuth-adgangstoken";
            tokenLabel.TabIndex = 4;
            tokenBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tokenBox.Location = new System.Drawing.Point(15, 84);
            tokenBox.Name = "tokenBox";
            tokenBox.Size = new System.Drawing.Size(526, 20);
            tokenBox.TabIndex = 5;
            tokenBox.UseSystemPasswordChar = true;
            connectButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            connectButton.Location = new System.Drawing.Point(550, 82);
            connectButton.Name = "connectButton";
            connectButton.Size = new System.Drawing.Size(135, 24);
            connectButton.Text = "Forbind med token";
            connectButton.TabIndex = 6;
            connectButton.UseVisualStyleBackColor = true;
            connectionLabel.AutoSize = true;
            connectionLabel.Location = new System.Drawing.Point(12, 113);
            connectionLabel.Name = "connectionLabel";
            connectionLabel.Text = "Åbn Zoom Workplace, log ind, og deltag i et testmøde.";
            connectionLabel.TabIndex = 7;

            screenLabel.AutoSize = true;
            screenLabel.Location = new System.Drawing.Point(12, 147);
            screenLabel.Name = "screenLabel";
            screenLabel.Text = "Skærm";
            screenLabel.TabIndex = 8;
            screenBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            screenBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            screenBox.Location = new System.Drawing.Point(15, 166);
            screenBox.Name = "screenBox";
            screenBox.Size = new System.Drawing.Size(526, 21);
            screenBox.TabIndex = 9;
            refreshButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            refreshButton.Location = new System.Drawing.Point(550, 164);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new System.Drawing.Size(135, 24);
            refreshButton.Text = "Opdater skærme";
            refreshButton.TabIndex = 10;
            refreshButton.UseVisualStyleBackColor = true;

            soundBox.AutoSize = true;
            soundBox.Checked = true;
            soundBox.Location = new System.Drawing.Point(15, 205);
            soundBox.Name = "soundBox";
            soundBox.Text = "Del computerlyd";
            soundBox.TabIndex = 11;
            audioModeLabel.AutoSize = true;
            audioModeLabel.Location = new System.Drawing.Point(142, 206);
            audioModeLabel.Name = "audioModeLabel";
            audioModeLabel.Text = "Lydtilstand";
            audioModeLabel.TabIndex = 12;
            audioModeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            audioModeBox.Items.AddRange(new object[] { "Brug Zooms valg", "Mono", "Stereo" });
            audioModeBox.Location = new System.Drawing.Point(204, 202);
            audioModeBox.Name = "audioModeBox";
            audioModeBox.Size = new System.Drawing.Size(132, 21);
            audioModeBox.TabIndex = 13;
            optimizeBox.AutoSize = true;
            optimizeBox.Checked = true;
            optimizeBox.Location = new System.Drawing.Point(361, 205);
            optimizeBox.Name = "optimizeBox";
            optimizeBox.Text = "Optimer til video";
            optimizeBox.TabIndex = 14;

            startButton.Enabled = false;
            startButton.Location = new System.Drawing.Point(15, 239);
            startButton.Name = "startButton";
            startButton.Size = new System.Drawing.Size(120, 29);
            startButton.Text = "Start deling";
            startButton.TabIndex = 15;
            startButton.UseVisualStyleBackColor = true;
            stopButton.Enabled = false;
            stopButton.Location = new System.Drawing.Point(141, 239);
            stopButton.Name = "stopButton";
            stopButton.Size = new System.Drawing.Size(120, 29);
            stopButton.Text = "Stop deling";
            stopButton.TabIndex = 16;
            stopButton.UseVisualStyleBackColor = true;
            pauseButton.Enabled = false;
            pauseButton.Location = new System.Drawing.Point(267, 239);
            pauseButton.Name = "pauseButton";
            pauseButton.Size = new System.Drawing.Size(151, 29);
            pauseButton.Text = "Sæt på pause / fortsæt";
            pauseButton.TabIndex = 17;
            pauseButton.UseVisualStyleBackColor = true;
            statusButton.Enabled = false;
            statusButton.Location = new System.Drawing.Point(424, 239);
            statusButton.Name = "statusButton";
            statusButton.Size = new System.Drawing.Size(120, 29);
            statusButton.Text = "Læs Zoom-status";
            statusButton.TabIndex = 18;
            statusButton.UseVisualStyleBackColor = true;

            logLabel.AutoSize = true;
            logLabel.Location = new System.Drawing.Point(12, 286);
            logLabel.Name = "logLabel";
            logLabel.Text = "Zoom API-log";
            logLabel.TabIndex = 19;
            logBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            logBox.Location = new System.Drawing.Point(15, 304);
            logBox.Multiline = true;
            logBox.Name = "logBox";
            logBox.ReadOnly = true;
            logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            logBox.Size = new System.Drawing.Size(670, 208);
            logBox.TabIndex = 20;
            eventTimer.Interval = 100;

            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 527);
            Controls.Add(clientIdLabel);
            Controls.Add(clientIdBox);
            Controls.Add(loginButton);
            Controls.Add(forgetLoginButton);
            Controls.Add(tokenLabel);
            Controls.Add(tokenBox);
            Controls.Add(connectButton);
            Controls.Add(connectionLabel);
            Controls.Add(screenLabel);
            Controls.Add(screenBox);
            Controls.Add(refreshButton);
            Controls.Add(soundBox);
            Controls.Add(audioModeLabel);
            Controls.Add(audioModeBox);
            Controls.Add(optimizeBox);
            Controls.Add(startButton);
            Controls.Add(stopButton);
            Controls.Add(pauseButton);
            Controls.Add(statusButton);
            Controls.Add(logLabel);
            Controls.Add(logBox);
            MinimumSize = new System.Drawing.Size(640, 456);
            Name = "ShareTestForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Zoom-delingstest";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
