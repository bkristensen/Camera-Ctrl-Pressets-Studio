namespace ZoomShareTest
{
    partial class ShareTestForm
    {
        private System.ComponentModel.IContainer components;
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

            tokenLabel.AutoSize = true;
            tokenLabel.Location = new System.Drawing.Point(12, 14);
            tokenLabel.Name = "tokenLabel";
            tokenLabel.Text = "Zoom OAuth-adgangstoken";
            tokenLabel.TabIndex = 0;
            tokenBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tokenBox.Location = new System.Drawing.Point(15, 33);
            tokenBox.Name = "tokenBox";
            tokenBox.Size = new System.Drawing.Size(526, 20);
            tokenBox.TabIndex = 1;
            tokenBox.UseSystemPasswordChar = true;
            connectButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            connectButton.Location = new System.Drawing.Point(550, 31);
            connectButton.Name = "connectButton";
            connectButton.Size = new System.Drawing.Size(135, 24);
            connectButton.Text = "Forbind til Zoom";
            connectButton.TabIndex = 2;
            connectButton.UseVisualStyleBackColor = true;
            connectionLabel.AutoSize = true;
            connectionLabel.Location = new System.Drawing.Point(12, 62);
            connectionLabel.Name = "connectionLabel";
            connectionLabel.Text = "Åbn Zoom Workplace, log ind, og deltag i et testmøde.";
            connectionLabel.TabIndex = 3;

            screenLabel.AutoSize = true;
            screenLabel.Location = new System.Drawing.Point(12, 96);
            screenLabel.Name = "screenLabel";
            screenLabel.Text = "Skærm";
            screenLabel.TabIndex = 4;
            screenBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            screenBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            screenBox.Location = new System.Drawing.Point(15, 115);
            screenBox.Name = "screenBox";
            screenBox.Size = new System.Drawing.Size(526, 21);
            screenBox.TabIndex = 5;
            refreshButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            refreshButton.Location = new System.Drawing.Point(550, 113);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new System.Drawing.Size(135, 24);
            refreshButton.Text = "Opdater skærme";
            refreshButton.TabIndex = 6;
            refreshButton.UseVisualStyleBackColor = true;

            soundBox.AutoSize = true;
            soundBox.Checked = true;
            soundBox.Location = new System.Drawing.Point(15, 154);
            soundBox.Name = "soundBox";
            soundBox.Text = "Del computerlyd";
            soundBox.TabIndex = 7;
            audioModeLabel.AutoSize = true;
            audioModeLabel.Location = new System.Drawing.Point(142, 155);
            audioModeLabel.Name = "audioModeLabel";
            audioModeLabel.Text = "Lydtilstand";
            audioModeLabel.TabIndex = 8;
            audioModeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            audioModeBox.Items.AddRange(new object[] { "Brug Zooms valg", "Mono", "Stereo" });
            audioModeBox.Location = new System.Drawing.Point(204, 151);
            audioModeBox.Name = "audioModeBox";
            audioModeBox.Size = new System.Drawing.Size(132, 21);
            audioModeBox.TabIndex = 9;
            optimizeBox.AutoSize = true;
            optimizeBox.Checked = true;
            optimizeBox.Location = new System.Drawing.Point(361, 154);
            optimizeBox.Name = "optimizeBox";
            optimizeBox.Text = "Optimer til video";
            optimizeBox.TabIndex = 10;

            startButton.Enabled = false;
            startButton.Location = new System.Drawing.Point(15, 188);
            startButton.Name = "startButton";
            startButton.Size = new System.Drawing.Size(120, 29);
            startButton.Text = "Start deling";
            startButton.TabIndex = 11;
            startButton.UseVisualStyleBackColor = true;
            stopButton.Enabled = false;
            stopButton.Location = new System.Drawing.Point(141, 188);
            stopButton.Name = "stopButton";
            stopButton.Size = new System.Drawing.Size(120, 29);
            stopButton.Text = "Stop deling";
            stopButton.TabIndex = 12;
            stopButton.UseVisualStyleBackColor = true;
            pauseButton.Enabled = false;
            pauseButton.Location = new System.Drawing.Point(267, 188);
            pauseButton.Name = "pauseButton";
            pauseButton.Size = new System.Drawing.Size(151, 29);
            pauseButton.Text = "Sæt på pause / fortsæt";
            pauseButton.TabIndex = 13;
            pauseButton.UseVisualStyleBackColor = true;
            statusButton.Enabled = false;
            statusButton.Location = new System.Drawing.Point(424, 188);
            statusButton.Name = "statusButton";
            statusButton.Size = new System.Drawing.Size(120, 29);
            statusButton.Text = "Læs Zoom-status";
            statusButton.TabIndex = 14;
            statusButton.UseVisualStyleBackColor = true;

            logLabel.AutoSize = true;
            logLabel.Location = new System.Drawing.Point(12, 235);
            logLabel.Name = "logLabel";
            logLabel.Text = "Zoom API-log";
            logLabel.TabIndex = 15;
            logBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            logBox.Location = new System.Drawing.Point(15, 253);
            logBox.Multiline = true;
            logBox.Name = "logBox";
            logBox.ReadOnly = true;
            logBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            logBox.Size = new System.Drawing.Size(670, 208);
            logBox.TabIndex = 16;
            eventTimer.Interval = 100;

            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 476);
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
            MinimumSize = new System.Drawing.Size(640, 405);
            Name = "ShareTestForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Zoom-delingstest";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
