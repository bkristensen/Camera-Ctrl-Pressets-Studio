using System.Drawing;
using System.Windows.Forms;

namespace CameraControlStudio
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.settingsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.settingsTabs = new CameraControlStudio.BlueTabControl();
            this.presetsTab = new System.Windows.Forms.TabPage();
            this.presetCategories = new CameraControlStudio.BlueTabControl();
            this.permanentPresetsTab = new System.Windows.Forms.TabPage();
            this.permanentPanel = new System.Windows.Forms.TableLayoutPanel();
            this.permanentList = new System.Windows.Forms.ListBox();
            this.permanentActions = new System.Windows.Forms.FlowLayoutPanel();
            this.addPermanent = new CameraControlStudio.BlueButton();
            this.editPermanent = new CameraControlStudio.BlueButton();
            this.updatePermanent = new CameraControlStudio.BlueButton();
            this.deletePermanent = new CameraControlStudio.BlueButton();
            this.movePermanentUp = new CameraControlStudio.BlueButton();
            this.movePermanentDown = new CameraControlStudio.BlueButton();
            this.transitionsTab = new System.Windows.Forms.TabPage();
            this.transitionFields = new System.Windows.Forms.TableLayoutPanel();
            this.useTransitionSpeed = new CameraControlStudio.BlueCheckBox();
            this.transitionSpeedLabel = new System.Windows.Forms.Label();
            this.transitionSpeedPercent = new CameraControlStudio.BlueNumericUpDown();
            this.secondsLabel = new System.Windows.Forms.Label();
            this.seconds = new CameraControlStudio.BlueNumericUpDown();
            this.generalTab = new System.Windows.Forms.TabPage();
            this.settingsCategories = new CameraControlStudio.BlueTabControl();
            this.motionTab = new System.Windows.Forms.TabPage();
            this.motionGroup = new CameraControlStudio.BlueGroupBox();
            this.movementScroll = new System.Windows.Forms.Panel();
            this.generalFields = new System.Windows.Forms.TableLayoutPanel();
            this.finePanLabel = new System.Windows.Forms.Label();
            this.finePanPercent = new CameraControlStudio.BlueNumericUpDown();
            this.panStepsLabel = new System.Windows.Forms.Label();
            this.panSteps = new CameraControlStudio.BlueNumericUpDown();
            this.fastPanStepsLabel = new System.Windows.Forms.Label();
            this.fastPanSteps = new CameraControlStudio.BlueNumericUpDown();
            this.directionSeparator = new CameraControlStudio.MainViewSeparator();
            this.reverseX = new CameraControlStudio.BlueCheckBox();
            this.reverseY = new CameraControlStudio.BlueCheckBox();
            this.cameraButtonSeparator = new CameraControlStudio.MainViewSeparator();
            this.panWithCameraButton = new CameraControlStudio.BlueCheckBox();
            this.doubleClickForCameraSource = new CameraControlStudio.BlueCheckBox();
            this.localMotionShortcuts = new CameraControlStudio.BlueCheckBox();
            this.zoomTab = new System.Windows.Forms.TabPage();
            this.zoomFields = new System.Windows.Forms.TableLayoutPanel();
            this.zoomStepsLabel = new System.Windows.Forms.Label();
            this.zoomSteps = new CameraControlStudio.BlueNumericUpDown();
            this.applicationTab = new System.Windows.Forms.TabPage();
            this.applicationScroll = new System.Windows.Forms.Panel();
            this.applicationFields = new System.Windows.Forms.TableLayoutPanel();
            this.windowGroup = new CameraControlStudio.BlueGroupBox();
            this.windowFields = new System.Windows.Forms.TableLayoutPanel();
            this.streamingCheck = new CameraControlStudio.BlueCheckBox();
            this.alwaysTop = new CameraControlStudio.BlueCheckBox();
            this.languageGroup = new CameraControlStudio.BlueGroupBox();
            this.language = new System.Windows.Forms.ComboBox();
            this.shortcutsGroup = new CameraControlStudio.BlueGroupBox();
            this.shortcutButtons = new System.Windows.Forms.TableLayoutPanel();
            this.createDesktopShortcut = new CameraControlStudio.BlueButton();
            this.pinToTaskbar = new CameraControlStudio.BlueButton();
            this.pinToStart = new CameraControlStudio.BlueButton();
            this.imageTab = new System.Windows.Forms.TabPage();
            this.videoLayout = new System.Windows.Forms.TableLayoutPanel();
            this.videoStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.loadVideoControls = new CameraControlStudio.BlueButton();
            this.noVideoControls = new System.Windows.Forms.Label();
            this.imagePages = new System.Windows.Forms.TableLayoutPanel();
            this.imageCategories = new CameraControlStudio.BlueTabControl();
            this.focusTab = new System.Windows.Forms.TabPage();
            this.focusPanel = new System.Windows.Forms.Panel();
            this.gainControl = new CameraControlStudio.BlueGroupBox();
            this.gainAutomatic = new CameraControlStudio.BlueCheckBox();
            this.gainSlider = new System.Windows.Forms.TrackBar();
            this.exposureControl = new CameraControlStudio.BlueGroupBox();
            this.exposureAutomatic = new CameraControlStudio.BlueCheckBox();
            this.exposureSlider = new System.Windows.Forms.TrackBar();
            this.focusControl = new CameraControlStudio.BlueGroupBox();
            this.focusAutomatic = new CameraControlStudio.BlueCheckBox();
            this.focusSlider = new System.Windows.Forms.TrackBar();
            this.colourTab = new System.Windows.Forms.TabPage();
            this.colourPanel = new System.Windows.Forms.Panel();
            this.whiteBalanceControl = new CameraControlStudio.BlueGroupBox();
            this.whiteBalanceAutomatic = new CameraControlStudio.BlueCheckBox();
            this.whiteBalanceSlider = new System.Windows.Forms.TrackBar();
            this.saturationControl = new CameraControlStudio.BlueGroupBox();
            this.saturationAutomatic = new CameraControlStudio.BlueCheckBox();
            this.saturationSlider = new System.Windows.Forms.TrackBar();
            this.gammaControl = new CameraControlStudio.BlueGroupBox();
            this.gammaAutomatic = new CameraControlStudio.BlueCheckBox();
            this.gammaSlider = new System.Windows.Forms.TrackBar();
            this.hueControl = new CameraControlStudio.BlueGroupBox();
            this.hueAutomatic = new CameraControlStudio.BlueCheckBox();
            this.hueSlider = new System.Windows.Forms.TrackBar();
            this.lightTab = new System.Windows.Forms.TabPage();
            this.lightPanel = new System.Windows.Forms.Panel();
            this.contrastControl = new CameraControlStudio.BlueGroupBox();
            this.contrastAutomatic = new CameraControlStudio.BlueCheckBox();
            this.contrastSlider = new System.Windows.Forms.TrackBar();
            this.brightnessControl = new CameraControlStudio.BlueGroupBox();
            this.brightnessAutomatic = new CameraControlStudio.BlueCheckBox();
            this.brightnessSlider = new System.Windows.Forms.TrackBar();
            this.backlightControl = new CameraControlStudio.BlueGroupBox();
            this.backlightAutomatic = new CameraControlStudio.BlueCheckBox();
            this.backlightSlider = new System.Windows.Forms.TrackBar();
            this.sharpnessControl = new CameraControlStudio.BlueGroupBox();
            this.sharpnessAutomatic = new CameraControlStudio.BlueCheckBox();
            this.sharpnessSlider = new System.Windows.Forms.TrackBar();
            this.fieldOfViewTab = new System.Windows.Forms.TabPage();
            this.fieldOfViewFields = new System.Windows.Forms.TableLayoutPanel();
            this.startupFovLabel = new System.Windows.Forms.Label();
            this.startupFov = new System.Windows.Forms.ListBox();
            this.allowFov = new CameraControlStudio.BlueCheckBox();
            this.adjustFovAtLimits = new CameraControlStudio.BlueCheckBox();
            this.resetVideoControls = new CameraControlStudio.BlueButton();
            this.profilesTab = new System.Windows.Forms.TabPage();
            this.profilesPanel = new System.Windows.Forms.TableLayoutPanel();
            this.profilesList = new System.Windows.Forms.ListBox();
            this.profileActions = new System.Windows.Forms.FlowLayoutPanel();
            this.newProfile = new CameraControlStudio.BlueButton();
            this.copyProfile = new CameraControlStudio.BlueButton();
            this.renameProfile = new CameraControlStudio.BlueButton();
            this.profileNote = new System.Windows.Forms.Label();
            this.aboutTab = new System.Windows.Forms.TabPage();
            this.contactCategories = new CameraControlStudio.BlueTabControl();
            this.contactTab = new System.Windows.Forms.TabPage();
            this.issueGroups = new System.Windows.Forms.FlowLayoutPanel();
            this.reportGroup = new CameraControlStudio.BlueGroupBox();
            this.githubActions = new CameraControlStudio.GitHubActions();
            this.logGroup = new CameraControlStudio.BlueGroupBox();
            this.logActions = new System.Windows.Forms.FlowLayoutPanel();
            this.logSettingsLink = new System.Windows.Forms.LinkLabel();
            this.showLogLink = new System.Windows.Forms.LinkLabel();
            this.aboutInfoTab = new System.Windows.Forms.TabPage();
            this.aboutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.credit = new System.Windows.Forms.Label();
            this.coffeeLink = new System.Windows.Forms.LinkLabel();
            this.versionLabel = new System.Windows.Forms.Label();
            this.reviewInvitation = new System.Windows.Forms.Label();
            this.storeReviewLink = new System.Windows.Forms.LinkLabel();
            this.openGuideButton = new CameraControlStudio.BlueButton();
            this.developerLogo = new System.Windows.Forms.PictureBox();
            this.settingsFooter = new System.Windows.Forms.TableLayoutPanel();
            this.settingsStatus = new System.Windows.Forms.Label();
            this.closeSettings = new CameraControlStudio.BlueButton();
            this.settingsLayout.SuspendLayout();
            this.settingsTabs.SuspendLayout();
            this.presetsTab.SuspendLayout();
            this.presetCategories.SuspendLayout();
            this.permanentPresetsTab.SuspendLayout();
            this.permanentPanel.SuspendLayout();
            this.permanentActions.SuspendLayout();
            this.transitionsTab.SuspendLayout();
            this.transitionFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transitionSpeedPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.seconds)).BeginInit();
            this.generalTab.SuspendLayout();
            this.settingsCategories.SuspendLayout();
            this.motionTab.SuspendLayout();
            this.motionGroup.SuspendLayout();
            this.movementScroll.SuspendLayout();
            this.generalFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.finePanPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panSteps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fastPanSteps)).BeginInit();
            this.zoomTab.SuspendLayout();
            this.zoomFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.zoomSteps)).BeginInit();
            this.applicationTab.SuspendLayout();
            this.applicationScroll.SuspendLayout();
            this.applicationFields.SuspendLayout();
            this.windowGroup.SuspendLayout();
            this.windowFields.SuspendLayout();
            this.languageGroup.SuspendLayout();
            this.shortcutsGroup.SuspendLayout();
            this.shortcutButtons.SuspendLayout();
            this.imageTab.SuspendLayout();
            this.videoLayout.SuspendLayout();
            this.videoStatus.SuspendLayout();
            this.imagePages.SuspendLayout();
            this.imageCategories.SuspendLayout();
            this.focusTab.SuspendLayout();
            this.focusPanel.SuspendLayout();
            this.gainControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gainSlider)).BeginInit();
            this.exposureControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.exposureSlider)).BeginInit();
            this.focusControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.focusSlider)).BeginInit();
            this.colourTab.SuspendLayout();
            this.colourPanel.SuspendLayout();
            this.whiteBalanceControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.whiteBalanceSlider)).BeginInit();
            this.saturationControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.saturationSlider)).BeginInit();
            this.gammaControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gammaSlider)).BeginInit();
            this.hueControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hueSlider)).BeginInit();
            this.lightTab.SuspendLayout();
            this.lightPanel.SuspendLayout();
            this.contrastControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.contrastSlider)).BeginInit();
            this.brightnessControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.brightnessSlider)).BeginInit();
            this.backlightControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.backlightSlider)).BeginInit();
            this.sharpnessControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sharpnessSlider)).BeginInit();
            this.fieldOfViewTab.SuspendLayout();
            this.fieldOfViewFields.SuspendLayout();
            this.profilesTab.SuspendLayout();
            this.profilesPanel.SuspendLayout();
            this.profileActions.SuspendLayout();
            this.aboutTab.SuspendLayout();
            this.contactCategories.SuspendLayout();
            this.contactTab.SuspendLayout();
            this.issueGroups.SuspendLayout();
            this.reportGroup.SuspendLayout();
            this.logGroup.SuspendLayout();
            this.logActions.SuspendLayout();
            this.aboutInfoTab.SuspendLayout();
            this.aboutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.developerLogo)).BeginInit();
            this.settingsFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // settingsLayout
            // 
            this.settingsLayout.ColumnCount = 1;
            this.settingsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsLayout.Controls.Add(this.settingsTabs, 0, 0);
            this.settingsLayout.Controls.Add(this.settingsFooter, 0, 1);
            this.settingsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsLayout.Location = new System.Drawing.Point(0, 0);
            this.settingsLayout.Name = "settingsLayout";
            this.settingsLayout.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
            this.settingsLayout.RowCount = 2;
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.settingsLayout.Size = new System.Drawing.Size(570, 630);
            this.settingsLayout.TabIndex = 0;
            // 
            // settingsTabs
            // 
            this.settingsTabs.Controls.Add(this.presetsTab);
            this.settingsTabs.Controls.Add(this.generalTab);
            this.settingsTabs.Controls.Add(this.imageTab);
            this.settingsTabs.Controls.Add(this.profilesTab);
            this.settingsTabs.Controls.Add(this.aboutTab);
            this.settingsTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsTabs.ForeColor = System.Drawing.Color.White;
            this.settingsTabs.Location = new System.Drawing.Point(13, 8);
            this.settingsTabs.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.settingsTabs.Name = "settingsTabs";
            this.settingsTabs.SelectedIndex = 0;
            this.settingsTabs.Size = new System.Drawing.Size(544, 577);
            this.settingsTabs.TabIndex = 0;
            // 
            // presetsTab
            // 
            this.presetsTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.presetsTab.Controls.Add(this.presetCategories);
            this.presetsTab.Location = new System.Drawing.Point(4, 29);
            this.presetsTab.Margin = new System.Windows.Forms.Padding(4);
            this.presetsTab.Name = "presetsTab";
            this.presetsTab.Padding = new System.Windows.Forms.Padding(10);
            this.presetsTab.Size = new System.Drawing.Size(536, 544);
            this.presetsTab.TabIndex = 2;
            this.presetsTab.Text = "Presets";
            // 
            // presetCategories
            // 
            this.presetCategories.Controls.Add(this.permanentPresetsTab);
            this.presetCategories.Controls.Add(this.transitionsTab);
            this.presetCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.presetCategories.Location = new System.Drawing.Point(10, 10);
            this.presetCategories.Multiline = true;
            this.presetCategories.Name = "presetCategories";
            this.presetCategories.SelectedIndex = 0;
            this.presetCategories.Size = new System.Drawing.Size(516, 524);
            this.presetCategories.TabIndex = 0;
            // 
            // permanentPresetsTab
            // 
            this.permanentPresetsTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.permanentPresetsTab.Controls.Add(this.permanentPanel);
            this.permanentPresetsTab.Location = new System.Drawing.Point(4, 29);
            this.permanentPresetsTab.Name = "permanentPresetsTab";
            this.permanentPresetsTab.Padding = new System.Windows.Forms.Padding(4);
            this.permanentPresetsTab.Size = new System.Drawing.Size(508, 491);
            this.permanentPresetsTab.TabIndex = 0;
            this.permanentPresetsTab.Text = "Permanent presets";
            // 
            // permanentPanel
            // 
            this.permanentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.permanentPanel.ColumnCount = 1;
            this.permanentPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.permanentPanel.Controls.Add(this.permanentList, 0, 0);
            this.permanentPanel.Controls.Add(this.permanentActions, 0, 1);
            this.permanentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.permanentPanel.Location = new System.Drawing.Point(4, 4);
            this.permanentPanel.Margin = new System.Windows.Forms.Padding(0);
            this.permanentPanel.Name = "permanentPanel";
            this.permanentPanel.RowCount = 2;
            this.permanentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.permanentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.permanentPanel.Size = new System.Drawing.Size(500, 483);
            this.permanentPanel.TabIndex = 0;
            // 
            // permanentList
            // 
            this.permanentList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.permanentList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.permanentList.ForeColor = System.Drawing.Color.White;
            this.permanentList.IntegralHeight = false;
            this.permanentList.ItemHeight = 20;
            this.permanentList.Location = new System.Drawing.Point(4, 4);
            this.permanentList.Margin = new System.Windows.Forms.Padding(4);
            this.permanentList.Name = "permanentList";
            this.permanentList.Size = new System.Drawing.Size(492, 437);
            this.permanentList.TabIndex = 0;
            // 
            // permanentActions
            // 
            this.permanentActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.permanentActions.Controls.Add(this.addPermanent);
            this.permanentActions.Controls.Add(this.editPermanent);
            this.permanentActions.Controls.Add(this.updatePermanent);
            this.permanentActions.Controls.Add(this.deletePermanent);
            this.permanentActions.Controls.Add(this.movePermanentUp);
            this.permanentActions.Controls.Add(this.movePermanentDown);
            this.permanentActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.permanentActions.Location = new System.Drawing.Point(4, 445);
            this.permanentActions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.permanentActions.Name = "permanentActions";
            this.permanentActions.Size = new System.Drawing.Size(492, 38);
            this.permanentActions.TabIndex = 1;
            this.permanentActions.WrapContents = false;
            // 
            // addPermanent
            // 
            this.addPermanent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.addPermanent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addPermanent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addPermanent.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.addPermanent.ForeColor = System.Drawing.Color.White;
            this.addPermanent.Location = new System.Drawing.Point(2, 3);
            this.addPermanent.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.addPermanent.Name = "addPermanent";
            this.addPermanent.Primary = false;
            this.addPermanent.Size = new System.Drawing.Size(32, 30);
            this.addPermanent.TabIndex = 0;
            this.addPermanent.Text = "+";
            this.addPermanent.UseVisualStyleBackColor = false;
            // 
            // editPermanent
            // 
            this.editPermanent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.editPermanent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.editPermanent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editPermanent.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.editPermanent.ForeColor = System.Drawing.Color.White;
            this.editPermanent.Location = new System.Drawing.Point(38, 3);
            this.editPermanent.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.editPermanent.Name = "editPermanent";
            this.editPermanent.Primary = false;
            this.editPermanent.Size = new System.Drawing.Size(32, 30);
            this.editPermanent.TabIndex = 1;
            this.editPermanent.Text = "✎";
            this.editPermanent.UseVisualStyleBackColor = false;
            // 
            // updatePermanent
            // 
            this.updatePermanent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.updatePermanent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.updatePermanent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updatePermanent.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.updatePermanent.ForeColor = System.Drawing.Color.White;
            this.updatePermanent.Location = new System.Drawing.Point(74, 3);
            this.updatePermanent.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.updatePermanent.Name = "updatePermanent";
            this.updatePermanent.Primary = false;
            this.updatePermanent.Size = new System.Drawing.Size(32, 30);
            this.updatePermanent.TabIndex = 2;
            this.updatePermanent.Text = "↻";
            this.updatePermanent.UseVisualStyleBackColor = false;
            // 
            // deletePermanent
            // 
            this.deletePermanent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.deletePermanent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deletePermanent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deletePermanent.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.deletePermanent.ForeColor = System.Drawing.Color.White;
            this.deletePermanent.Location = new System.Drawing.Point(110, 3);
            this.deletePermanent.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.deletePermanent.Name = "deletePermanent";
            this.deletePermanent.Primary = false;
            this.deletePermanent.Size = new System.Drawing.Size(32, 30);
            this.deletePermanent.TabIndex = 3;
            this.deletePermanent.Text = "−";
            this.deletePermanent.UseVisualStyleBackColor = false;
            // 
            // movePermanentUp
            // 
            this.movePermanentUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.movePermanentUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.movePermanentUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.movePermanentUp.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.movePermanentUp.ForeColor = System.Drawing.Color.White;
            this.movePermanentUp.Location = new System.Drawing.Point(146, 3);
            this.movePermanentUp.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.movePermanentUp.Name = "movePermanentUp";
            this.movePermanentUp.Primary = false;
            this.movePermanentUp.Size = new System.Drawing.Size(32, 30);
            this.movePermanentUp.TabIndex = 4;
            this.movePermanentUp.Text = "↑";
            this.movePermanentUp.UseVisualStyleBackColor = false;
            // 
            // movePermanentDown
            // 
            this.movePermanentDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.movePermanentDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.movePermanentDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.movePermanentDown.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.movePermanentDown.ForeColor = System.Drawing.Color.White;
            this.movePermanentDown.Location = new System.Drawing.Point(182, 3);
            this.movePermanentDown.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.movePermanentDown.Name = "movePermanentDown";
            this.movePermanentDown.Primary = false;
            this.movePermanentDown.Size = new System.Drawing.Size(32, 30);
            this.movePermanentDown.TabIndex = 5;
            this.movePermanentDown.Text = "↓";
            this.movePermanentDown.UseVisualStyleBackColor = false;
            // 
            // transitionsTab
            // 
            this.transitionsTab.AutoScroll = true;
            this.transitionsTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.transitionsTab.Controls.Add(this.transitionFields);
            this.transitionsTab.Location = new System.Drawing.Point(4, 29);
            this.transitionsTab.Name = "transitionsTab";
            this.transitionsTab.Padding = new System.Windows.Forms.Padding(4);
            this.transitionsTab.Size = new System.Drawing.Size(508, 491);
            this.transitionsTab.TabIndex = 1;
            this.transitionsTab.Text = "Transitions";
            // 
            // transitionFields
            // 
            this.transitionFields.AutoSize = true;
            this.transitionFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.transitionFields.ColumnCount = 2;
            this.transitionFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.transitionFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.transitionFields.Controls.Add(this.useTransitionSpeed, 0, 0);
            this.transitionFields.Controls.Add(this.transitionSpeedLabel, 0, 1);
            this.transitionFields.Controls.Add(this.transitionSpeedPercent, 1, 1);
            this.transitionFields.Controls.Add(this.secondsLabel, 0, 2);
            this.transitionFields.Controls.Add(this.seconds, 1, 2);
            this.transitionFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.transitionFields.Location = new System.Drawing.Point(4, 4);
            this.transitionFields.Name = "transitionFields";
            this.transitionFields.RowCount = 3;
            this.transitionFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.transitionFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.transitionFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.transitionFields.Size = new System.Drawing.Size(500, 130);
            this.transitionFields.TabIndex = 0;
            // 
            // useTransitionSpeed
            // 
            this.useTransitionSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.transitionFields.SetColumnSpan(this.useTransitionSpeed, 2);
            this.useTransitionSpeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.useTransitionSpeed.Location = new System.Drawing.Point(4, 2);
            this.useTransitionSpeed.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.useTransitionSpeed.Name = "useTransitionSpeed";
            this.useTransitionSpeed.Size = new System.Drawing.Size(492, 38);
            this.useTransitionSpeed.TabIndex = 0;
            this.useTransitionSpeed.Text = "Use speed for preset transitions";
            this.useTransitionSpeed.UseVisualStyleBackColor = false;
            // 
            // transitionSpeedLabel
            // 
            this.transitionSpeedLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.transitionSpeedLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.transitionSpeedLabel.Location = new System.Drawing.Point(4, 42);
            this.transitionSpeedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.transitionSpeedLabel.Name = "transitionSpeedLabel";
            this.transitionSpeedLabel.Size = new System.Drawing.Size(392, 46);
            this.transitionSpeedLabel.TabIndex = 1;
            this.transitionSpeedLabel.Text = "Transition speed (%/s)";
            this.transitionSpeedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // transitionSpeedPercent
            // 
            this.transitionSpeedPercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.transitionSpeedPercent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.transitionSpeedPercent.Enabled = false;
            this.transitionSpeedPercent.ForeColor = System.Drawing.Color.White;
            this.transitionSpeedPercent.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.transitionSpeedPercent.Location = new System.Drawing.Point(404, 46);
            this.transitionSpeedPercent.Margin = new System.Windows.Forms.Padding(4);
            this.transitionSpeedPercent.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.transitionSpeedPercent.MinimumSize = new System.Drawing.Size(65, 0);
            this.transitionSpeedPercent.Name = "transitionSpeedPercent";
            this.transitionSpeedPercent.Size = new System.Drawing.Size(92, 27);
            this.transitionSpeedPercent.TabIndex = 2;
            this.transitionSpeedPercent.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // secondsLabel
            // 
            this.secondsLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.secondsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondsLabel.Location = new System.Drawing.Point(4, 88);
            this.secondsLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.secondsLabel.Name = "secondsLabel";
            this.secondsLabel.Size = new System.Drawing.Size(392, 42);
            this.secondsLabel.TabIndex = 3;
            this.secondsLabel.Text = "Transition (sec.)";
            this.secondsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // seconds
            // 
            this.seconds.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.seconds.DecimalPlaces = 1;
            this.seconds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seconds.ForeColor = System.Drawing.Color.White;
            this.seconds.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.seconds.Location = new System.Drawing.Point(404, 92);
            this.seconds.Margin = new System.Windows.Forms.Padding(4);
            this.seconds.Maximum = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.seconds.MinimumSize = new System.Drawing.Size(65, 0);
            this.seconds.Name = "seconds";
            this.seconds.Size = new System.Drawing.Size(92, 27);
            this.seconds.TabIndex = 4;
            this.seconds.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // generalTab
            // 
            this.generalTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.generalTab.Controls.Add(this.settingsCategories);
            this.generalTab.Location = new System.Drawing.Point(4, 29);
            this.generalTab.Margin = new System.Windows.Forms.Padding(4);
            this.generalTab.Name = "generalTab";
            this.generalTab.Padding = new System.Windows.Forms.Padding(10);
            this.generalTab.Size = new System.Drawing.Size(536, 544);
            this.generalTab.TabIndex = 0;
            this.generalTab.Text = "Settings";
            // 
            // settingsCategories
            // 
            this.settingsCategories.Controls.Add(this.motionTab);
            this.settingsCategories.Controls.Add(this.zoomTab);
            this.settingsCategories.Controls.Add(this.applicationTab);
            this.settingsCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsCategories.Location = new System.Drawing.Point(10, 10);
            this.settingsCategories.Multiline = true;
            this.settingsCategories.Name = "settingsCategories";
            this.settingsCategories.SelectedIndex = 0;
            this.settingsCategories.Size = new System.Drawing.Size(516, 524);
            this.settingsCategories.TabIndex = 0;
            // 
            // motionTab
            // 
            this.motionTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.motionTab.Controls.Add(this.motionGroup);
            this.motionTab.Location = new System.Drawing.Point(4, 29);
            this.motionTab.Name = "motionTab";
            this.motionTab.Size = new System.Drawing.Size(508, 491);
            this.motionTab.TabIndex = 0;
            this.motionTab.Text = "Panning";
            // 
            // motionGroup
            // 
            this.motionGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.motionGroup.Controls.Add(this.movementScroll);
            this.motionGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motionGroup.ForeColor = System.Drawing.Color.White;
            this.motionGroup.Location = new System.Drawing.Point(0, 0);
            this.motionGroup.Name = "motionGroup";
            this.motionGroup.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.motionGroup.Size = new System.Drawing.Size(508, 491);
            this.motionGroup.TabIndex = 0;
            this.motionGroup.TabStop = false;
            this.motionGroup.Text = "Pan and tilt";
            // 
            // movementScroll
            // 
            this.movementScroll.AutoScroll = true;
            this.movementScroll.Controls.Add(this.generalFields);
            this.movementScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.movementScroll.Location = new System.Drawing.Point(5, 24);
            this.movementScroll.Name = "movementScroll";
            this.movementScroll.Size = new System.Drawing.Size(498, 463);
            this.movementScroll.TabIndex = 0;
            // 
            // generalFields
            // 
            this.generalFields.AutoSize = true;
            this.generalFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.generalFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.generalFields.ColumnCount = 2;
            this.generalFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.generalFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.generalFields.Controls.Add(this.finePanLabel, 0, 0);
            this.generalFields.Controls.Add(this.finePanPercent, 1, 0);
            this.generalFields.Controls.Add(this.panStepsLabel, 0, 1);
            this.generalFields.Controls.Add(this.panSteps, 1, 1);
            this.generalFields.Controls.Add(this.fastPanStepsLabel, 0, 2);
            this.generalFields.Controls.Add(this.fastPanSteps, 1, 2);
            this.generalFields.Controls.Add(this.directionSeparator, 0, 3);
            this.generalFields.Controls.Add(this.reverseX, 0, 4);
            this.generalFields.Controls.Add(this.reverseY, 0, 5);
            this.generalFields.Controls.Add(this.cameraButtonSeparator, 0, 6);
            this.generalFields.Controls.Add(this.panWithCameraButton, 0, 7);
            this.generalFields.Controls.Add(this.doubleClickForCameraSource, 0, 8);
            this.generalFields.Controls.Add(this.localMotionShortcuts, 0, 9);
            this.generalFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.generalFields.Location = new System.Drawing.Point(0, 0);
            this.generalFields.Margin = new System.Windows.Forms.Padding(0);
            this.generalFields.Name = "generalFields";
            this.generalFields.RowCount = 10;
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.generalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.generalFields.Size = new System.Drawing.Size(498, 352);
            this.generalFields.TabIndex = 0;
            // 
            // finePanLabel
            // 
            this.finePanLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.finePanLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.finePanLabel.Location = new System.Drawing.Point(4, 0);
            this.finePanLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.finePanLabel.Name = "finePanLabel";
            this.finePanLabel.Size = new System.Drawing.Size(390, 46);
            this.finePanLabel.TabIndex = 0;
            this.finePanLabel.Text = "Fine speed (% of Normal)";
            this.finePanLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // finePanPercent
            // 
            this.finePanPercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.finePanPercent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.finePanPercent.ForeColor = System.Drawing.Color.White;
            this.finePanPercent.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.finePanPercent.Location = new System.Drawing.Point(402, 4);
            this.finePanPercent.Margin = new System.Windows.Forms.Padding(4);
            this.finePanPercent.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.finePanPercent.MinimumSize = new System.Drawing.Size(65, 0);
            this.finePanPercent.Name = "finePanPercent";
            this.finePanPercent.Size = new System.Drawing.Size(92, 27);
            this.finePanPercent.TabIndex = 1;
            this.finePanPercent.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // panStepsLabel
            // 
            this.panStepsLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.panStepsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panStepsLabel.Location = new System.Drawing.Point(4, 46);
            this.panStepsLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.panStepsLabel.Name = "panStepsLabel";
            this.panStepsLabel.Size = new System.Drawing.Size(390, 36);
            this.panStepsLabel.TabIndex = 2;
            this.panStepsLabel.Text = "Normal pan steps";
            this.panStepsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panSteps
            // 
            this.panSteps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.panSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panSteps.ForeColor = System.Drawing.Color.White;
            this.panSteps.Location = new System.Drawing.Point(402, 50);
            this.panSteps.Margin = new System.Windows.Forms.Padding(4);
            this.panSteps.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.panSteps.MinimumSize = new System.Drawing.Size(65, 0);
            this.panSteps.Name = "panSteps";
            this.panSteps.Size = new System.Drawing.Size(92, 27);
            this.panSteps.TabIndex = 3;
            this.panSteps.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // fastPanStepsLabel
            // 
            this.fastPanStepsLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.fastPanStepsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fastPanStepsLabel.Location = new System.Drawing.Point(4, 82);
            this.fastPanStepsLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fastPanStepsLabel.Name = "fastPanStepsLabel";
            this.fastPanStepsLabel.Size = new System.Drawing.Size(390, 36);
            this.fastPanStepsLabel.TabIndex = 4;
            this.fastPanStepsLabel.Text = "Fast pan steps";
            this.fastPanStepsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fastPanSteps
            // 
            this.fastPanSteps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.fastPanSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fastPanSteps.ForeColor = System.Drawing.Color.White;
            this.fastPanSteps.Location = new System.Drawing.Point(402, 86);
            this.fastPanSteps.Margin = new System.Windows.Forms.Padding(4);
            this.fastPanSteps.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.fastPanSteps.MinimumSize = new System.Drawing.Size(65, 0);
            this.fastPanSteps.Name = "fastPanSteps";
            this.fastPanSteps.Size = new System.Drawing.Size(92, 27);
            this.fastPanSteps.TabIndex = 5;
            this.fastPanSteps.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // directionSeparator
            // 
            this.generalFields.SetColumnSpan(this.directionSeparator, 2);
            this.directionSeparator.Dock = System.Windows.Forms.DockStyle.Fill;
            this.directionSeparator.Location = new System.Drawing.Point(4, 118);
            this.directionSeparator.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.directionSeparator.Name = "directionSeparator";
            this.directionSeparator.Size = new System.Drawing.Size(490, 12);
            this.directionSeparator.TabIndex = 6;
            this.directionSeparator.TabStop = false;
            // 
            // reverseX
            // 
            this.reverseX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.generalFields.SetColumnSpan(this.reverseX, 2);
            this.reverseX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reverseX.Location = new System.Drawing.Point(4, 134);
            this.reverseX.Margin = new System.Windows.Forms.Padding(4);
            this.reverseX.Name = "reverseX";
            this.reverseX.Size = new System.Drawing.Size(490, 34);
            this.reverseX.TabIndex = 7;
            this.reverseX.Text = "Camera pan reverse left / right";
            this.reverseX.UseVisualStyleBackColor = false;
            // 
            // reverseY
            // 
            this.reverseY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.generalFields.SetColumnSpan(this.reverseY, 2);
            this.reverseY.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reverseY.Location = new System.Drawing.Point(4, 176);
            this.reverseY.Margin = new System.Windows.Forms.Padding(4);
            this.reverseY.Name = "reverseY";
            this.reverseY.Size = new System.Drawing.Size(490, 34);
            this.reverseY.TabIndex = 8;
            this.reverseY.Text = "Camera pan reverse up / down";
            this.reverseY.UseVisualStyleBackColor = false;
            // 
            // cameraButtonSeparator
            // 
            this.generalFields.SetColumnSpan(this.cameraButtonSeparator, 2);
            this.cameraButtonSeparator.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cameraButtonSeparator.Location = new System.Drawing.Point(4, 214);
            this.cameraButtonSeparator.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cameraButtonSeparator.Name = "cameraButtonSeparator";
            this.cameraButtonSeparator.Size = new System.Drawing.Size(490, 12);
            this.cameraButtonSeparator.TabIndex = 9;
            this.cameraButtonSeparator.TabStop = false;
            // 
            // panWithCameraButton
            // 
            this.panWithCameraButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.panWithCameraButton.Checked = true;
            this.panWithCameraButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this.generalFields.SetColumnSpan(this.panWithCameraButton, 2);
            this.panWithCameraButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panWithCameraButton.ForeColor = System.Drawing.Color.White;
            this.panWithCameraButton.Location = new System.Drawing.Point(4, 230);
            this.panWithCameraButton.Margin = new System.Windows.Forms.Padding(4);
            this.panWithCameraButton.Name = "panWithCameraButton";
            this.panWithCameraButton.Size = new System.Drawing.Size(490, 34);
            this.panWithCameraButton.TabIndex = 10;
            this.panWithCameraButton.Text = "Drag the camera button to pan and tilt";
            this.panWithCameraButton.UseVisualStyleBackColor = false;
            // 
            // doubleClickForCameraSource
            // 
            this.doubleClickForCameraSource.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.doubleClickForCameraSource.Checked = true;
            this.doubleClickForCameraSource.CheckState = System.Windows.Forms.CheckState.Checked;
            this.generalFields.SetColumnSpan(this.doubleClickForCameraSource, 2);
            this.doubleClickForCameraSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.doubleClickForCameraSource.ForeColor = System.Drawing.Color.White;
            this.doubleClickForCameraSource.Location = new System.Drawing.Point(4, 272);
            this.doubleClickForCameraSource.Margin = new System.Windows.Forms.Padding(4);
            this.doubleClickForCameraSource.Name = "doubleClickForCameraSource";
            this.doubleClickForCameraSource.Size = new System.Drawing.Size(490, 34);
            this.doubleClickForCameraSource.TabIndex = 11;
            this.doubleClickForCameraSource.Text = "Double-click the camera button to choose a source";
            this.doubleClickForCameraSource.UseVisualStyleBackColor = false;
            //
            // localMotionShortcuts
            //
            this.localMotionShortcuts.BackColor = System.Drawing.Color.FromArgb(9, 52, 94);
            this.generalFields.SetColumnSpan(this.localMotionShortcuts, 2);
            this.localMotionShortcuts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.localMotionShortcuts.ForeColor = System.Drawing.Color.White;
            this.localMotionShortcuts.Location = new System.Drawing.Point(4, 314);
            this.localMotionShortcuts.Margin = new System.Windows.Forms.Padding(4);
            this.localMotionShortcuts.Name = "localMotionShortcuts";
            this.localMotionShortcuts.Size = new System.Drawing.Size(490, 34);
            this.localMotionShortcuts.TabIndex = 12;
            this.localMotionShortcuts.Text = "Use arrow keys and mouse wheel for camera control";
            this.localMotionShortcuts.UseVisualStyleBackColor = false;
            // 
            // zoomTab
            // 
            this.zoomTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.zoomTab.Controls.Add(this.zoomFields);
            this.zoomTab.Location = new System.Drawing.Point(4, 54);
            this.zoomTab.Name = "zoomTab";
            this.zoomTab.Padding = new System.Windows.Forms.Padding(4);
            this.zoomTab.Size = new System.Drawing.Size(164, 0);
            this.zoomTab.TabIndex = 1;
            this.zoomTab.Text = "Zoom";
            // 
            // zoomFields
            // 
            this.zoomFields.AutoSize = true;
            this.zoomFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.zoomFields.ColumnCount = 2;
            this.zoomFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.zoomFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.zoomFields.Controls.Add(this.zoomStepsLabel, 0, 0);
            this.zoomFields.Controls.Add(this.zoomSteps, 1, 0);
            this.zoomFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.zoomFields.Location = new System.Drawing.Point(4, 4);
            this.zoomFields.Name = "zoomFields";
            this.zoomFields.RowCount = 1;
            this.zoomFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.zoomFields.Size = new System.Drawing.Size(156, 42);
            this.zoomFields.TabIndex = 0;
            // 
            // zoomStepsLabel
            // 
            this.zoomStepsLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.zoomStepsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zoomStepsLabel.Location = new System.Drawing.Point(4, 0);
            this.zoomStepsLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.zoomStepsLabel.Name = "zoomStepsLabel";
            this.zoomStepsLabel.Size = new System.Drawing.Size(48, 42);
            this.zoomStepsLabel.TabIndex = 0;
            this.zoomStepsLabel.Text = "Zoom steps";
            this.zoomStepsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // zoomSteps
            // 
            this.zoomSteps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.zoomSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zoomSteps.ForeColor = System.Drawing.Color.White;
            this.zoomSteps.Location = new System.Drawing.Point(60, 4);
            this.zoomSteps.Margin = new System.Windows.Forms.Padding(4);
            this.zoomSteps.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.zoomSteps.MinimumSize = new System.Drawing.Size(65, 0);
            this.zoomSteps.Name = "zoomSteps";
            this.zoomSteps.Size = new System.Drawing.Size(92, 27);
            this.zoomSteps.TabIndex = 1;
            this.zoomSteps.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // applicationTab
            // 
            this.applicationTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.applicationTab.Controls.Add(this.applicationScroll);
            this.applicationTab.Location = new System.Drawing.Point(4, 54);
            this.applicationTab.Name = "applicationTab";
            this.applicationTab.Size = new System.Drawing.Size(164, 0);
            this.applicationTab.TabIndex = 2;
            this.applicationTab.Text = "Application";
            // 
            // applicationScroll
            // 
            this.applicationScroll.AutoScroll = true;
            this.applicationScroll.Controls.Add(this.applicationFields);
            this.applicationScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.applicationScroll.Location = new System.Drawing.Point(0, 0);
            this.applicationScroll.Name = "applicationScroll";
            this.applicationScroll.Size = new System.Drawing.Size(164, 0);
            this.applicationScroll.TabIndex = 0;
            // 
            // applicationFields
            // 
            this.applicationFields.AutoSize = true;
            this.applicationFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.applicationFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.applicationFields.ColumnCount = 1;
            this.applicationFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.applicationFields.Controls.Add(this.windowGroup, 0, 0);
            this.applicationFields.Controls.Add(this.languageGroup, 0, 1);
            this.applicationFields.Controls.Add(this.shortcutsGroup, 0, 2);
            this.applicationFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.applicationFields.Location = new System.Drawing.Point(0, 0);
            this.applicationFields.Name = "applicationFields";
            this.applicationFields.Padding = new System.Windows.Forms.Padding(4);
            this.applicationFields.RowCount = 3;
            this.applicationFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 119F));
            this.applicationFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.applicationFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.applicationFields.Size = new System.Drawing.Size(164, 392);
            this.applicationFields.TabIndex = 0;
            // 
            // windowGroup
            // 
            this.windowGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.windowGroup.Controls.Add(this.windowFields);
            this.windowGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.windowGroup.ForeColor = System.Drawing.Color.White;
            this.windowGroup.Location = new System.Drawing.Point(7, 7);
            this.windowGroup.Name = "windowGroup";
            this.windowGroup.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.windowGroup.Size = new System.Drawing.Size(150, 113);
            this.windowGroup.TabIndex = 0;
            this.windowGroup.TabStop = false;
            this.windowGroup.Text = "Window and streaming";
            // 
            // windowFields
            // 
            this.windowFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.windowFields.ColumnCount = 1;
            this.windowFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.windowFields.Controls.Add(this.streamingCheck, 0, 0);
            this.windowFields.Controls.Add(this.alwaysTop, 0, 1);
            this.windowFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.windowFields.Location = new System.Drawing.Point(5, 24);
            this.windowFields.Name = "windowFields";
            this.windowFields.RowCount = 2;
            this.windowFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.windowFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.windowFields.Size = new System.Drawing.Size(140, 85);
            this.windowFields.TabIndex = 0;
            // 
            // streamingCheck
            // 
            this.streamingCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.streamingCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.streamingCheck.Location = new System.Drawing.Point(4, 4);
            this.streamingCheck.Margin = new System.Windows.Forms.Padding(4);
            this.streamingCheck.Name = "streamingCheck";
            this.streamingCheck.Size = new System.Drawing.Size(132, 44);
            this.streamingCheck.TabIndex = 10;
            this.streamingCheck.Text = "Ask whether streaming has started before using the camera";
            this.streamingCheck.UseVisualStyleBackColor = false;
            // 
            // alwaysTop
            // 
            this.alwaysTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.alwaysTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alwaysTop.Location = new System.Drawing.Point(4, 56);
            this.alwaysTop.Margin = new System.Windows.Forms.Padding(4);
            this.alwaysTop.Name = "alwaysTop";
            this.alwaysTop.Size = new System.Drawing.Size(132, 25);
            this.alwaysTop.TabIndex = 11;
            this.alwaysTop.Text = "Always on top";
            this.alwaysTop.UseVisualStyleBackColor = false;
            // 
            // languageGroup
            // 
            this.languageGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.languageGroup.Controls.Add(this.language);
            this.languageGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.languageGroup.ForeColor = System.Drawing.Color.White;
            this.languageGroup.Location = new System.Drawing.Point(7, 126);
            this.languageGroup.Name = "languageGroup";
            this.languageGroup.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.languageGroup.Size = new System.Drawing.Size(150, 59);
            this.languageGroup.TabIndex = 1;
            this.languageGroup.TabStop = false;
            this.languageGroup.Text = "Profile language";
            // 
            // language
            // 
            this.language.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.language.Dock = System.Windows.Forms.DockStyle.Top;
            this.language.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.language.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.language.ForeColor = System.Drawing.Color.White;
            this.language.ItemHeight = 22;
            this.language.Location = new System.Drawing.Point(5, 24);
            this.language.Margin = new System.Windows.Forms.Padding(4);
            this.language.Name = "language";
            this.language.Size = new System.Drawing.Size(140, 28);
            this.language.TabIndex = 13;
            // 
            // shortcutsGroup
            // 
            this.shortcutsGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.shortcutsGroup.Controls.Add(this.shortcutButtons);
            this.shortcutsGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.shortcutsGroup.ForeColor = System.Drawing.Color.White;
            this.shortcutsGroup.Location = new System.Drawing.Point(7, 191);
            this.shortcutsGroup.Name = "shortcutsGroup";
            this.shortcutsGroup.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.shortcutsGroup.Size = new System.Drawing.Size(150, 194);
            this.shortcutsGroup.TabIndex = 2;
            this.shortcutsGroup.TabStop = false;
            this.shortcutsGroup.Text = "Shortcuts";
            // 
            // shortcutButtons
            // 
            this.shortcutButtons.ColumnCount = 1;
            this.shortcutButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.shortcutButtons.Controls.Add(this.createDesktopShortcut, 0, 0);
            this.shortcutButtons.Controls.Add(this.pinToTaskbar, 0, 1);
            this.shortcutButtons.Controls.Add(this.pinToStart, 0, 2);
            this.shortcutButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.shortcutButtons.Location = new System.Drawing.Point(5, 24);
            this.shortcutButtons.Name = "shortcutButtons";
            this.shortcutButtons.RowCount = 3;
            this.shortcutButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.shortcutButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.shortcutButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.shortcutButtons.Size = new System.Drawing.Size(140, 166);
            this.shortcutButtons.TabIndex = 0;
            // 
            // createDesktopShortcut
            // 
            this.createDesktopShortcut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.createDesktopShortcut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.createDesktopShortcut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.createDesktopShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createDesktopShortcut.ForeColor = System.Drawing.Color.White;
            this.createDesktopShortcut.Location = new System.Drawing.Point(3, 3);
            this.createDesktopShortcut.Name = "createDesktopShortcut";
            this.createDesktopShortcut.Primary = false;
            this.createDesktopShortcut.Size = new System.Drawing.Size(134, 49);
            this.createDesktopShortcut.TabIndex = 0;
            this.createDesktopShortcut.Text = "Create desktop shortcut";
            this.createDesktopShortcut.UseVisualStyleBackColor = false;
            // 
            // pinToTaskbar
            // 
            this.pinToTaskbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.pinToTaskbar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pinToTaskbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pinToTaskbar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pinToTaskbar.ForeColor = System.Drawing.Color.White;
            this.pinToTaskbar.Location = new System.Drawing.Point(3, 58);
            this.pinToTaskbar.Name = "pinToTaskbar";
            this.pinToTaskbar.Primary = false;
            this.pinToTaskbar.Size = new System.Drawing.Size(134, 49);
            this.pinToTaskbar.TabIndex = 1;
            this.pinToTaskbar.Text = "Pin to taskbar";
            this.pinToTaskbar.UseVisualStyleBackColor = false;
            // 
            // pinToStart
            // 
            this.pinToStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.pinToStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pinToStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pinToStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pinToStart.ForeColor = System.Drawing.Color.White;
            this.pinToStart.Location = new System.Drawing.Point(3, 113);
            this.pinToStart.Name = "pinToStart";
            this.pinToStart.Primary = false;
            this.pinToStart.Size = new System.Drawing.Size(134, 50);
            this.pinToStart.TabIndex = 2;
            this.pinToStart.Text = "Pin to Start menu";
            this.pinToStart.UseVisualStyleBackColor = false;
            // 
            // imageTab
            // 
            this.imageTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.imageTab.Controls.Add(this.videoLayout);
            this.imageTab.Location = new System.Drawing.Point(4, 29);
            this.imageTab.Margin = new System.Windows.Forms.Padding(4);
            this.imageTab.Name = "imageTab";
            this.imageTab.Padding = new System.Windows.Forms.Padding(10);
            this.imageTab.Size = new System.Drawing.Size(536, 544);
            this.imageTab.TabIndex = 1;
            this.imageTab.Text = "Video";
            // 
            // videoLayout
            // 
            this.videoLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.videoLayout.ColumnCount = 1;
            this.videoLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.videoLayout.Controls.Add(this.videoStatus, 0, 0);
            this.videoLayout.Controls.Add(this.imagePages, 0, 1);
            this.videoLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.videoLayout.Location = new System.Drawing.Point(10, 10);
            this.videoLayout.Name = "videoLayout";
            this.videoLayout.RowCount = 2;
            this.videoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.videoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.videoLayout.Size = new System.Drawing.Size(516, 524);
            this.videoLayout.TabIndex = 0;
            // 
            // videoStatus
            // 
            this.videoStatus.AutoSize = true;
            this.videoStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.videoStatus.Controls.Add(this.loadVideoControls);
            this.videoStatus.Controls.Add(this.noVideoControls);
            this.videoStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.videoStatus.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.videoStatus.Location = new System.Drawing.Point(3, 3);
            this.videoStatus.Name = "videoStatus";
            this.videoStatus.Size = new System.Drawing.Size(510, 78);
            this.videoStatus.TabIndex = 0;
            this.videoStatus.WrapContents = false;
            // 
            // loadVideoControls
            // 
            this.loadVideoControls.AutoSize = true;
            this.loadVideoControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.loadVideoControls.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loadVideoControls.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loadVideoControls.ForeColor = System.Drawing.Color.White;
            this.loadVideoControls.Location = new System.Drawing.Point(3, 3);
            this.loadVideoControls.Name = "loadVideoControls";
            this.loadVideoControls.Primary = false;
            this.loadVideoControls.Size = new System.Drawing.Size(157, 32);
            this.loadVideoControls.TabIndex = 0;
            this.loadVideoControls.Text = "Load image controls";
            this.loadVideoControls.UseVisualStyleBackColor = false;
            // 
            // noVideoControls
            // 
            this.noVideoControls.AutoSize = true;
            this.noVideoControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.noVideoControls.Location = new System.Drawing.Point(3, 38);
            this.noVideoControls.MaximumSize = new System.Drawing.Size(246, 0);
            this.noVideoControls.Name = "noVideoControls";
            this.noVideoControls.Size = new System.Drawing.Size(200, 40);
            this.noVideoControls.TabIndex = 1;
            this.noVideoControls.Text = "No image controls available through the driver.";
            // 
            // imagePages
            // 
            this.imagePages.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.imagePages.ColumnCount = 1;
            this.imagePages.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.imagePages.Controls.Add(this.imageCategories, 0, 0);
            this.imagePages.Controls.Add(this.resetVideoControls, 0, 1);
            this.imagePages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imagePages.Location = new System.Drawing.Point(3, 87);
            this.imagePages.Name = "imagePages";
            this.imagePages.RowCount = 2;
            this.imagePages.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.imagePages.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.imagePages.Size = new System.Drawing.Size(510, 434);
            this.imagePages.TabIndex = 1;
            // 
            // imageCategories
            // 
            this.imageCategories.Controls.Add(this.focusTab);
            this.imageCategories.Controls.Add(this.colourTab);
            this.imageCategories.Controls.Add(this.lightTab);
            this.imageCategories.Controls.Add(this.fieldOfViewTab);
            this.imageCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imageCategories.Location = new System.Drawing.Point(3, 3);
            this.imageCategories.Multiline = true;
            this.imageCategories.Name = "imageCategories";
            this.imageCategories.SelectedIndex = 0;
            this.imageCategories.Size = new System.Drawing.Size(504, 390);
            this.imageCategories.TabIndex = 0;
            // 
            // focusTab
            // 
            this.focusTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.focusTab.Controls.Add(this.focusPanel);
            this.focusTab.Location = new System.Drawing.Point(4, 29);
            this.focusTab.Name = "focusTab";
            this.focusTab.Size = new System.Drawing.Size(496, 357);
            this.focusTab.TabIndex = 0;
            this.focusTab.Text = "Focus and exposure";
            // 
            // focusPanel
            // 
            this.focusPanel.AutoScroll = true;
            this.focusPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.focusPanel.Controls.Add(this.gainControl);
            this.focusPanel.Controls.Add(this.exposureControl);
            this.focusPanel.Controls.Add(this.focusControl);
            this.focusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.focusPanel.Location = new System.Drawing.Point(0, 0);
            this.focusPanel.Name = "focusPanel";
            this.focusPanel.Size = new System.Drawing.Size(496, 357);
            this.focusPanel.TabIndex = 0;
            // 
            // gainControl
            // 
            this.gainControl.AutoSize = true;
            this.gainControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.gainControl.Controls.Add(this.gainAutomatic);
            this.gainControl.Controls.Add(this.gainSlider);
            this.gainControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.gainControl.ForeColor = System.Drawing.Color.White;
            this.gainControl.Location = new System.Drawing.Point(0, 150);
            this.gainControl.Name = "gainControl";
            this.gainControl.Size = new System.Drawing.Size(496, 75);
            this.gainControl.TabIndex = 2;
            this.gainControl.TabStop = false;
            this.gainControl.Tag = "Gain";
            this.gainControl.Text = "Gain";
            // 
            // gainAutomatic
            // 
            this.gainAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.gainAutomatic.Location = new System.Drawing.Point(3, 49);
            this.gainAutomatic.Name = "gainAutomatic";
            this.gainAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.gainAutomatic.Size = new System.Drawing.Size(490, 23);
            this.gainAutomatic.TabIndex = 1;
            this.gainAutomatic.Text = "Automatic";
            this.gainAutomatic.UseVisualStyleBackColor = true;
            // 
            // gainSlider
            // 
            this.gainSlider.AutoSize = false;
            this.gainSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.gainSlider.Location = new System.Drawing.Point(3, 23);
            this.gainSlider.Maximum = 1000;
            this.gainSlider.Name = "gainSlider";
            this.gainSlider.Size = new System.Drawing.Size(490, 26);
            this.gainSlider.TabIndex = 0;
            this.gainSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // exposureControl
            // 
            this.exposureControl.AutoSize = true;
            this.exposureControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.exposureControl.Controls.Add(this.exposureAutomatic);
            this.exposureControl.Controls.Add(this.exposureSlider);
            this.exposureControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.exposureControl.ForeColor = System.Drawing.Color.White;
            this.exposureControl.Location = new System.Drawing.Point(0, 75);
            this.exposureControl.Name = "exposureControl";
            this.exposureControl.Size = new System.Drawing.Size(496, 75);
            this.exposureControl.TabIndex = 1;
            this.exposureControl.TabStop = false;
            this.exposureControl.Tag = "Exposure";
            this.exposureControl.Text = "Exposure";
            // 
            // exposureAutomatic
            // 
            this.exposureAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.exposureAutomatic.Location = new System.Drawing.Point(3, 49);
            this.exposureAutomatic.Name = "exposureAutomatic";
            this.exposureAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.exposureAutomatic.Size = new System.Drawing.Size(490, 23);
            this.exposureAutomatic.TabIndex = 1;
            this.exposureAutomatic.Text = "Automatic";
            this.exposureAutomatic.UseVisualStyleBackColor = true;
            // 
            // exposureSlider
            // 
            this.exposureSlider.AutoSize = false;
            this.exposureSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.exposureSlider.Location = new System.Drawing.Point(3, 23);
            this.exposureSlider.Maximum = 1000;
            this.exposureSlider.Name = "exposureSlider";
            this.exposureSlider.Size = new System.Drawing.Size(490, 26);
            this.exposureSlider.TabIndex = 0;
            this.exposureSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // focusControl
            // 
            this.focusControl.AutoSize = true;
            this.focusControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.focusControl.Controls.Add(this.focusAutomatic);
            this.focusControl.Controls.Add(this.focusSlider);
            this.focusControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.focusControl.ForeColor = System.Drawing.Color.White;
            this.focusControl.Location = new System.Drawing.Point(0, 0);
            this.focusControl.Name = "focusControl";
            this.focusControl.Size = new System.Drawing.Size(496, 75);
            this.focusControl.TabIndex = 0;
            this.focusControl.TabStop = false;
            this.focusControl.Tag = "Focus";
            this.focusControl.Text = "Focus";
            // 
            // focusAutomatic
            // 
            this.focusAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.focusAutomatic.Location = new System.Drawing.Point(3, 49);
            this.focusAutomatic.Name = "focusAutomatic";
            this.focusAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.focusAutomatic.Size = new System.Drawing.Size(490, 23);
            this.focusAutomatic.TabIndex = 1;
            this.focusAutomatic.Text = "Automatic";
            this.focusAutomatic.UseVisualStyleBackColor = true;
            // 
            // focusSlider
            // 
            this.focusSlider.AutoSize = false;
            this.focusSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.focusSlider.Location = new System.Drawing.Point(3, 23);
            this.focusSlider.Maximum = 1000;
            this.focusSlider.Name = "focusSlider";
            this.focusSlider.Size = new System.Drawing.Size(490, 26);
            this.focusSlider.TabIndex = 0;
            this.focusSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // colourTab
            // 
            this.colourTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.colourTab.Controls.Add(this.colourPanel);
            this.colourTab.Location = new System.Drawing.Point(4, 104);
            this.colourTab.Name = "colourTab";
            this.colourTab.Size = new System.Drawing.Size(152, 0);
            this.colourTab.TabIndex = 1;
            this.colourTab.Text = "Colour";
            // 
            // colourPanel
            // 
            this.colourPanel.AutoScroll = true;
            this.colourPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.colourPanel.Controls.Add(this.whiteBalanceControl);
            this.colourPanel.Controls.Add(this.saturationControl);
            this.colourPanel.Controls.Add(this.gammaControl);
            this.colourPanel.Controls.Add(this.hueControl);
            this.colourPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.colourPanel.Location = new System.Drawing.Point(0, 0);
            this.colourPanel.Name = "colourPanel";
            this.colourPanel.Size = new System.Drawing.Size(152, 0);
            this.colourPanel.TabIndex = 0;
            // 
            // whiteBalanceControl
            // 
            this.whiteBalanceControl.AutoSize = true;
            this.whiteBalanceControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.whiteBalanceControl.Controls.Add(this.whiteBalanceAutomatic);
            this.whiteBalanceControl.Controls.Add(this.whiteBalanceSlider);
            this.whiteBalanceControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.whiteBalanceControl.ForeColor = System.Drawing.Color.White;
            this.whiteBalanceControl.Location = new System.Drawing.Point(0, 225);
            this.whiteBalanceControl.Name = "whiteBalanceControl";
            this.whiteBalanceControl.Size = new System.Drawing.Size(152, 75);
            this.whiteBalanceControl.TabIndex = 3;
            this.whiteBalanceControl.TabStop = false;
            this.whiteBalanceControl.Tag = "White balance";
            this.whiteBalanceControl.Text = "White balance";
            // 
            // whiteBalanceAutomatic
            // 
            this.whiteBalanceAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.whiteBalanceAutomatic.Location = new System.Drawing.Point(3, 49);
            this.whiteBalanceAutomatic.Name = "whiteBalanceAutomatic";
            this.whiteBalanceAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.whiteBalanceAutomatic.Size = new System.Drawing.Size(146, 23);
            this.whiteBalanceAutomatic.TabIndex = 1;
            this.whiteBalanceAutomatic.Text = "Automatic";
            this.whiteBalanceAutomatic.UseVisualStyleBackColor = true;
            // 
            // whiteBalanceSlider
            // 
            this.whiteBalanceSlider.AutoSize = false;
            this.whiteBalanceSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.whiteBalanceSlider.Location = new System.Drawing.Point(3, 23);
            this.whiteBalanceSlider.Maximum = 1000;
            this.whiteBalanceSlider.Name = "whiteBalanceSlider";
            this.whiteBalanceSlider.Size = new System.Drawing.Size(146, 26);
            this.whiteBalanceSlider.TabIndex = 0;
            this.whiteBalanceSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // saturationControl
            // 
            this.saturationControl.AutoSize = true;
            this.saturationControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.saturationControl.Controls.Add(this.saturationAutomatic);
            this.saturationControl.Controls.Add(this.saturationSlider);
            this.saturationControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.saturationControl.ForeColor = System.Drawing.Color.White;
            this.saturationControl.Location = new System.Drawing.Point(0, 150);
            this.saturationControl.Name = "saturationControl";
            this.saturationControl.Size = new System.Drawing.Size(152, 75);
            this.saturationControl.TabIndex = 2;
            this.saturationControl.TabStop = false;
            this.saturationControl.Tag = "Saturation";
            this.saturationControl.Text = "Saturation";
            // 
            // saturationAutomatic
            // 
            this.saturationAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.saturationAutomatic.Location = new System.Drawing.Point(3, 49);
            this.saturationAutomatic.Name = "saturationAutomatic";
            this.saturationAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.saturationAutomatic.Size = new System.Drawing.Size(146, 23);
            this.saturationAutomatic.TabIndex = 1;
            this.saturationAutomatic.Text = "Automatic";
            this.saturationAutomatic.UseVisualStyleBackColor = true;
            // 
            // saturationSlider
            // 
            this.saturationSlider.AutoSize = false;
            this.saturationSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.saturationSlider.Location = new System.Drawing.Point(3, 23);
            this.saturationSlider.Maximum = 1000;
            this.saturationSlider.Name = "saturationSlider";
            this.saturationSlider.Size = new System.Drawing.Size(146, 26);
            this.saturationSlider.TabIndex = 0;
            this.saturationSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // gammaControl
            // 
            this.gammaControl.AutoSize = true;
            this.gammaControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.gammaControl.Controls.Add(this.gammaAutomatic);
            this.gammaControl.Controls.Add(this.gammaSlider);
            this.gammaControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.gammaControl.ForeColor = System.Drawing.Color.White;
            this.gammaControl.Location = new System.Drawing.Point(0, 75);
            this.gammaControl.Name = "gammaControl";
            this.gammaControl.Size = new System.Drawing.Size(152, 75);
            this.gammaControl.TabIndex = 1;
            this.gammaControl.TabStop = false;
            this.gammaControl.Tag = "Gamma";
            this.gammaControl.Text = "Gamma";
            // 
            // gammaAutomatic
            // 
            this.gammaAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.gammaAutomatic.Location = new System.Drawing.Point(3, 49);
            this.gammaAutomatic.Name = "gammaAutomatic";
            this.gammaAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.gammaAutomatic.Size = new System.Drawing.Size(146, 23);
            this.gammaAutomatic.TabIndex = 1;
            this.gammaAutomatic.Text = "Automatic";
            this.gammaAutomatic.UseVisualStyleBackColor = true;
            // 
            // gammaSlider
            // 
            this.gammaSlider.AutoSize = false;
            this.gammaSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.gammaSlider.Location = new System.Drawing.Point(3, 23);
            this.gammaSlider.Maximum = 1000;
            this.gammaSlider.Name = "gammaSlider";
            this.gammaSlider.Size = new System.Drawing.Size(146, 26);
            this.gammaSlider.TabIndex = 0;
            this.gammaSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // hueControl
            // 
            this.hueControl.AutoSize = true;
            this.hueControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hueControl.Controls.Add(this.hueAutomatic);
            this.hueControl.Controls.Add(this.hueSlider);
            this.hueControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.hueControl.ForeColor = System.Drawing.Color.White;
            this.hueControl.Location = new System.Drawing.Point(0, 0);
            this.hueControl.Name = "hueControl";
            this.hueControl.Size = new System.Drawing.Size(152, 75);
            this.hueControl.TabIndex = 0;
            this.hueControl.TabStop = false;
            this.hueControl.Tag = "Hue";
            this.hueControl.Text = "Hue";
            // 
            // hueAutomatic
            // 
            this.hueAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.hueAutomatic.Location = new System.Drawing.Point(3, 49);
            this.hueAutomatic.Name = "hueAutomatic";
            this.hueAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.hueAutomatic.Size = new System.Drawing.Size(146, 23);
            this.hueAutomatic.TabIndex = 1;
            this.hueAutomatic.Text = "Automatic";
            this.hueAutomatic.UseVisualStyleBackColor = true;
            // 
            // hueSlider
            // 
            this.hueSlider.AutoSize = false;
            this.hueSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.hueSlider.Location = new System.Drawing.Point(3, 23);
            this.hueSlider.Maximum = 1000;
            this.hueSlider.Name = "hueSlider";
            this.hueSlider.Size = new System.Drawing.Size(146, 26);
            this.hueSlider.TabIndex = 0;
            this.hueSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lightTab
            // 
            this.lightTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.lightTab.Controls.Add(this.lightPanel);
            this.lightTab.Location = new System.Drawing.Point(4, 104);
            this.lightTab.Name = "lightTab";
            this.lightTab.Size = new System.Drawing.Size(152, 0);
            this.lightTab.TabIndex = 2;
            this.lightTab.Text = "Light and detail";
            // 
            // lightPanel
            // 
            this.lightPanel.AutoScroll = true;
            this.lightPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.lightPanel.Controls.Add(this.contrastControl);
            this.lightPanel.Controls.Add(this.brightnessControl);
            this.lightPanel.Controls.Add(this.backlightControl);
            this.lightPanel.Controls.Add(this.sharpnessControl);
            this.lightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightPanel.Location = new System.Drawing.Point(0, 0);
            this.lightPanel.Name = "lightPanel";
            this.lightPanel.Size = new System.Drawing.Size(152, 0);
            this.lightPanel.TabIndex = 0;
            // 
            // contrastControl
            // 
            this.contrastControl.AutoSize = true;
            this.contrastControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.contrastControl.Controls.Add(this.contrastAutomatic);
            this.contrastControl.Controls.Add(this.contrastSlider);
            this.contrastControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.contrastControl.ForeColor = System.Drawing.Color.White;
            this.contrastControl.Location = new System.Drawing.Point(0, 225);
            this.contrastControl.Name = "contrastControl";
            this.contrastControl.Size = new System.Drawing.Size(152, 75);
            this.contrastControl.TabIndex = 3;
            this.contrastControl.TabStop = false;
            this.contrastControl.Tag = "Contrast";
            this.contrastControl.Text = "Contrast";
            // 
            // contrastAutomatic
            // 
            this.contrastAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.contrastAutomatic.Location = new System.Drawing.Point(3, 49);
            this.contrastAutomatic.Name = "contrastAutomatic";
            this.contrastAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.contrastAutomatic.Size = new System.Drawing.Size(146, 23);
            this.contrastAutomatic.TabIndex = 1;
            this.contrastAutomatic.Text = "Automatic";
            this.contrastAutomatic.UseVisualStyleBackColor = true;
            // 
            // contrastSlider
            // 
            this.contrastSlider.AutoSize = false;
            this.contrastSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.contrastSlider.Location = new System.Drawing.Point(3, 23);
            this.contrastSlider.Maximum = 1000;
            this.contrastSlider.Name = "contrastSlider";
            this.contrastSlider.Size = new System.Drawing.Size(146, 26);
            this.contrastSlider.TabIndex = 0;
            this.contrastSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // brightnessControl
            // 
            this.brightnessControl.AutoSize = true;
            this.brightnessControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.brightnessControl.Controls.Add(this.brightnessAutomatic);
            this.brightnessControl.Controls.Add(this.brightnessSlider);
            this.brightnessControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.brightnessControl.ForeColor = System.Drawing.Color.White;
            this.brightnessControl.Location = new System.Drawing.Point(0, 150);
            this.brightnessControl.Name = "brightnessControl";
            this.brightnessControl.Size = new System.Drawing.Size(152, 75);
            this.brightnessControl.TabIndex = 2;
            this.brightnessControl.TabStop = false;
            this.brightnessControl.Tag = "Brightness";
            this.brightnessControl.Text = "Brightness";
            // 
            // brightnessAutomatic
            // 
            this.brightnessAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.brightnessAutomatic.Location = new System.Drawing.Point(3, 49);
            this.brightnessAutomatic.Name = "brightnessAutomatic";
            this.brightnessAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.brightnessAutomatic.Size = new System.Drawing.Size(146, 23);
            this.brightnessAutomatic.TabIndex = 1;
            this.brightnessAutomatic.Text = "Automatic";
            this.brightnessAutomatic.UseVisualStyleBackColor = true;
            // 
            // brightnessSlider
            // 
            this.brightnessSlider.AutoSize = false;
            this.brightnessSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.brightnessSlider.Location = new System.Drawing.Point(3, 23);
            this.brightnessSlider.Maximum = 1000;
            this.brightnessSlider.Name = "brightnessSlider";
            this.brightnessSlider.Size = new System.Drawing.Size(146, 26);
            this.brightnessSlider.TabIndex = 0;
            this.brightnessSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // backlightControl
            // 
            this.backlightControl.AutoSize = true;
            this.backlightControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.backlightControl.Controls.Add(this.backlightAutomatic);
            this.backlightControl.Controls.Add(this.backlightSlider);
            this.backlightControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.backlightControl.ForeColor = System.Drawing.Color.White;
            this.backlightControl.Location = new System.Drawing.Point(0, 75);
            this.backlightControl.Name = "backlightControl";
            this.backlightControl.Size = new System.Drawing.Size(152, 75);
            this.backlightControl.TabIndex = 1;
            this.backlightControl.TabStop = false;
            this.backlightControl.Tag = "Backlight compensation";
            this.backlightControl.Text = "Backlight compensation";
            // 
            // backlightAutomatic
            // 
            this.backlightAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.backlightAutomatic.Location = new System.Drawing.Point(3, 49);
            this.backlightAutomatic.Name = "backlightAutomatic";
            this.backlightAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.backlightAutomatic.Size = new System.Drawing.Size(146, 23);
            this.backlightAutomatic.TabIndex = 1;
            this.backlightAutomatic.Text = "Automatic";
            this.backlightAutomatic.UseVisualStyleBackColor = true;
            // 
            // backlightSlider
            // 
            this.backlightSlider.AutoSize = false;
            this.backlightSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.backlightSlider.Location = new System.Drawing.Point(3, 23);
            this.backlightSlider.Maximum = 1000;
            this.backlightSlider.Name = "backlightSlider";
            this.backlightSlider.Size = new System.Drawing.Size(146, 26);
            this.backlightSlider.TabIndex = 0;
            this.backlightSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // sharpnessControl
            // 
            this.sharpnessControl.AutoSize = true;
            this.sharpnessControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.sharpnessControl.Controls.Add(this.sharpnessAutomatic);
            this.sharpnessControl.Controls.Add(this.sharpnessSlider);
            this.sharpnessControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.sharpnessControl.ForeColor = System.Drawing.Color.White;
            this.sharpnessControl.Location = new System.Drawing.Point(0, 0);
            this.sharpnessControl.Name = "sharpnessControl";
            this.sharpnessControl.Size = new System.Drawing.Size(152, 75);
            this.sharpnessControl.TabIndex = 0;
            this.sharpnessControl.TabStop = false;
            this.sharpnessControl.Tag = "Sharpness";
            this.sharpnessControl.Text = "Sharpness";
            // 
            // sharpnessAutomatic
            // 
            this.sharpnessAutomatic.Dock = System.Windows.Forms.DockStyle.Top;
            this.sharpnessAutomatic.Location = new System.Drawing.Point(3, 49);
            this.sharpnessAutomatic.Name = "sharpnessAutomatic";
            this.sharpnessAutomatic.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.sharpnessAutomatic.Size = new System.Drawing.Size(146, 23);
            this.sharpnessAutomatic.TabIndex = 1;
            this.sharpnessAutomatic.Text = "Automatic";
            this.sharpnessAutomatic.UseVisualStyleBackColor = true;
            // 
            // sharpnessSlider
            // 
            this.sharpnessSlider.AutoSize = false;
            this.sharpnessSlider.Dock = System.Windows.Forms.DockStyle.Top;
            this.sharpnessSlider.Location = new System.Drawing.Point(3, 23);
            this.sharpnessSlider.Maximum = 1000;
            this.sharpnessSlider.Name = "sharpnessSlider";
            this.sharpnessSlider.Size = new System.Drawing.Size(146, 26);
            this.sharpnessSlider.TabIndex = 0;
            this.sharpnessSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // fieldOfViewTab
            // 
            this.fieldOfViewTab.AutoScroll = true;
            this.fieldOfViewTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.fieldOfViewTab.Controls.Add(this.fieldOfViewFields);
            this.fieldOfViewTab.Location = new System.Drawing.Point(4, 104);
            this.fieldOfViewTab.Name = "fieldOfViewTab";
            this.fieldOfViewTab.Padding = new System.Windows.Forms.Padding(4);
            this.fieldOfViewTab.Size = new System.Drawing.Size(152, 0);
            this.fieldOfViewTab.TabIndex = 3;
            this.fieldOfViewTab.Text = "Field of view";
            // 
            // fieldOfViewFields
            // 
            this.fieldOfViewFields.AutoSize = true;
            this.fieldOfViewFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fieldOfViewFields.ColumnCount = 2;
            this.fieldOfViewFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.fieldOfViewFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.fieldOfViewFields.Controls.Add(this.startupFovLabel, 0, 0);
            this.fieldOfViewFields.Controls.Add(this.startupFov, 1, 0);
            this.fieldOfViewFields.Controls.Add(this.allowFov, 0, 1);
            this.fieldOfViewFields.Controls.Add(this.adjustFovAtLimits, 0, 2);
            this.fieldOfViewFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.fieldOfViewFields.ForeColor = System.Drawing.Color.White;
            this.fieldOfViewFields.Location = new System.Drawing.Point(4, 4);
            this.fieldOfViewFields.Name = "fieldOfViewFields";
            this.fieldOfViewFields.RowCount = 3;
            this.fieldOfViewFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.fieldOfViewFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.fieldOfViewFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.fieldOfViewFields.Size = new System.Drawing.Size(144, 208);
            this.fieldOfViewFields.TabIndex = 0;
            // 
            // startupFovLabel
            // 
            this.startupFovLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.startupFovLabel.Location = new System.Drawing.Point(3, 0);
            this.startupFovLabel.Name = "startupFovLabel";
            this.startupFovLabel.Size = new System.Drawing.Size(63, 112);
            this.startupFovLabel.TabIndex = 0;
            this.startupFovLabel.Text = "Field of view at startup";
            this.startupFovLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // startupFov
            // 
            this.startupFov.AccessibleName = "Field of view at startup";
            this.startupFov.BackColor = System.Drawing.Color.FromArgb(5, 40, 79);
            this.startupFov.Dock = System.Windows.Forms.DockStyle.Fill;
            this.startupFov.ForeColor = System.Drawing.Color.White;
            this.startupFov.IntegralHeight = false;
            this.startupFov.ItemHeight = 20;
            this.startupFov.Location = new System.Drawing.Point(72, 3);
            this.startupFov.Name = "startupFov";
            this.startupFov.Size = new System.Drawing.Size(69, 106);
            this.startupFov.TabIndex = 1;
            // 
            // allowFov
            // 
            this.fieldOfViewFields.SetColumnSpan(this.allowFov, 2);
            this.allowFov.Dock = System.Windows.Forms.DockStyle.Fill;
            this.allowFov.Location = new System.Drawing.Point(3, 115);
            this.allowFov.Name = "allowFov";
            this.allowFov.Size = new System.Drawing.Size(138, 36);
            this.allowFov.TabIndex = 2;
            this.allowFov.Text = "Allow manual FOV changes";
            // 
            // adjustFovAtLimits
            // 
            this.adjustFovAtLimits.Checked = true;
            this.adjustFovAtLimits.CheckState = System.Windows.Forms.CheckState.Checked;
            this.fieldOfViewFields.SetColumnSpan(this.adjustFovAtLimits, 2);
            this.adjustFovAtLimits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adjustFovAtLimits.Location = new System.Drawing.Point(3, 157);
            this.adjustFovAtLimits.Name = "adjustFovAtLimits";
            this.adjustFovAtLimits.Size = new System.Drawing.Size(138, 48);
            this.adjustFovAtLimits.TabIndex = 3;
            this.adjustFovAtLimits.Text = "Adjust field of view at zoom and pan limits";
            // 
            // resetVideoControls
            // 
            this.resetVideoControls.AutoSize = true;
            this.resetVideoControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.resetVideoControls.Cursor = System.Windows.Forms.Cursors.Hand;
            this.resetVideoControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resetVideoControls.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.resetVideoControls.ForeColor = System.Drawing.Color.White;
            this.resetVideoControls.Location = new System.Drawing.Point(3, 399);
            this.resetVideoControls.MinimumSize = new System.Drawing.Size(0, 26);
            this.resetVideoControls.Name = "resetVideoControls";
            this.resetVideoControls.Primary = false;
            this.resetVideoControls.Size = new System.Drawing.Size(504, 32);
            this.resetVideoControls.TabIndex = 1;
            this.resetVideoControls.Text = "Reset image to driver defaults";
            this.resetVideoControls.UseVisualStyleBackColor = false;
            // 
            // profilesTab
            // 
            this.profilesTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.profilesTab.Controls.Add(this.profilesPanel);
            this.profilesTab.Location = new System.Drawing.Point(4, 29);
            this.profilesTab.Margin = new System.Windows.Forms.Padding(4);
            this.profilesTab.Name = "profilesTab";
            this.profilesTab.Padding = new System.Windows.Forms.Padding(10);
            this.profilesTab.Size = new System.Drawing.Size(536, 544);
            this.profilesTab.TabIndex = 3;
            this.profilesTab.Text = "Profiles";
            // 
            // profilesPanel
            // 
            this.profilesPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.profilesPanel.ColumnCount = 1;
            this.profilesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.profilesPanel.Controls.Add(this.profilesList, 0, 0);
            this.profilesPanel.Controls.Add(this.profileActions, 0, 1);
            this.profilesPanel.Controls.Add(this.profileNote, 0, 2);
            this.profilesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profilesPanel.Location = new System.Drawing.Point(10, 10);
            this.profilesPanel.Margin = new System.Windows.Forms.Padding(0);
            this.profilesPanel.Name = "profilesPanel";
            this.profilesPanel.RowCount = 3;
            this.profilesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.profilesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.profilesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.profilesPanel.Size = new System.Drawing.Size(516, 524);
            this.profilesPanel.TabIndex = 0;
            // 
            // profilesList
            // 
            this.profilesList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(40)))), ((int)(((byte)(79)))));
            this.profilesList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profilesList.ForeColor = System.Drawing.Color.White;
            this.profilesList.IntegralHeight = false;
            this.profilesList.ItemHeight = 20;
            this.profilesList.Location = new System.Drawing.Point(4, 4);
            this.profilesList.Margin = new System.Windows.Forms.Padding(4);
            this.profilesList.Name = "profilesList";
            this.profilesList.Size = new System.Drawing.Size(508, 428);
            this.profilesList.TabIndex = 0;
            // 
            // profileActions
            // 
            this.profileActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.profileActions.Controls.Add(this.newProfile);
            this.profileActions.Controls.Add(this.copyProfile);
            this.profileActions.Controls.Add(this.renameProfile);
            this.profileActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profileActions.Location = new System.Drawing.Point(4, 436);
            this.profileActions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.profileActions.Name = "profileActions";
            this.profileActions.Size = new System.Drawing.Size(508, 38);
            this.profileActions.TabIndex = 1;
            this.profileActions.WrapContents = false;
            // 
            // newProfile
            // 
            this.newProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.newProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.newProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newProfile.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.newProfile.ForeColor = System.Drawing.Color.White;
            this.newProfile.Location = new System.Drawing.Point(2, 3);
            this.newProfile.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.newProfile.Name = "newProfile";
            this.newProfile.Primary = false;
            this.newProfile.Size = new System.Drawing.Size(32, 30);
            this.newProfile.TabIndex = 0;
            this.newProfile.Text = "+";
            this.newProfile.UseVisualStyleBackColor = false;
            // 
            // copyProfile
            // 
            this.copyProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.copyProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.copyProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.copyProfile.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.copyProfile.ForeColor = System.Drawing.Color.White;
            this.copyProfile.Location = new System.Drawing.Point(38, 3);
            this.copyProfile.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.copyProfile.Name = "copyProfile";
            this.copyProfile.Primary = false;
            this.copyProfile.Size = new System.Drawing.Size(32, 30);
            this.copyProfile.TabIndex = 1;
            this.copyProfile.Text = "⧉";
            this.copyProfile.UseVisualStyleBackColor = false;
            // 
            // renameProfile
            // 
            this.renameProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.renameProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.renameProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.renameProfile.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.renameProfile.ForeColor = System.Drawing.Color.White;
            this.renameProfile.Location = new System.Drawing.Point(74, 3);
            this.renameProfile.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.renameProfile.Name = "renameProfile";
            this.renameProfile.Primary = false;
            this.renameProfile.Size = new System.Drawing.Size(32, 30);
            this.renameProfile.TabIndex = 2;
            this.renameProfile.Text = "✎";
            this.renameProfile.UseVisualStyleBackColor = false;
            // 
            // profileNote
            // 
            this.profileNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.profileNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profileNote.Location = new System.Drawing.Point(4, 474);
            this.profileNote.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.profileNote.Name = "profileNote";
            this.profileNote.Size = new System.Drawing.Size(508, 50);
            this.profileNote.TabIndex = 2;
            this.profileNote.Text = "Edit the active profile in Settings.";
            // 
            // aboutTab
            // 
            this.aboutTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.aboutTab.Controls.Add(this.contactCategories);
            this.aboutTab.Location = new System.Drawing.Point(4, 29);
            this.aboutTab.Margin = new System.Windows.Forms.Padding(4);
            this.aboutTab.Name = "aboutTab";
            this.aboutTab.Padding = new System.Windows.Forms.Padding(10);
            this.aboutTab.Size = new System.Drawing.Size(536, 544);
            this.aboutTab.TabIndex = 4;
            this.aboutTab.Text = "Contact & About";
            // 
            // contactCategories
            // 
            this.contactCategories.Controls.Add(this.aboutInfoTab);
            this.contactCategories.Controls.Add(this.contactTab);
            this.contactCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contactCategories.Location = new System.Drawing.Point(10, 10);
            this.contactCategories.Multiline = true;
            this.contactCategories.Name = "contactCategories";
            this.contactCategories.SelectedIndex = 0;
            this.contactCategories.Size = new System.Drawing.Size(516, 524);
            this.contactCategories.TabIndex = 0;
            // 
            // contactTab
            // 
            this.contactTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.contactTab.Controls.Add(this.issueGroups);
            this.contactTab.Location = new System.Drawing.Point(4, 29);
            this.contactTab.Name = "contactTab";
            this.contactTab.Size = new System.Drawing.Size(508, 491);
            this.contactTab.TabIndex = 1;
            this.contactTab.Text = "Contact";
            // 
            // issueGroups
            // 
            this.issueGroups.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.issueGroups.AutoScroll = true;
            this.issueGroups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.issueGroups.Controls.Add(this.reportGroup);
            this.issueGroups.Controls.Add(this.logGroup);
            this.issueGroups.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.issueGroups.Location = new System.Drawing.Point(0, 0);
            this.issueGroups.Name = "issueGroups";
            this.issueGroups.Size = new System.Drawing.Size(508, 491);
            this.issueGroups.TabIndex = 0;
            this.issueGroups.WrapContents = false;
            // 
            // reportGroup
            // 
            this.reportGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.reportGroup.Controls.Add(this.githubActions);
            this.reportGroup.ForeColor = System.Drawing.Color.White;
            this.reportGroup.Location = new System.Drawing.Point(3, 3);
            this.reportGroup.Name = "reportGroup";
            this.reportGroup.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.reportGroup.Size = new System.Drawing.Size(474, 325);
            this.reportGroup.TabIndex = 0;
            this.reportGroup.TabStop = false;
            this.reportGroup.Text = "Links and support";
            // 
            // githubActions
            // 
            this.githubActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.githubActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.githubActions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.githubActions.ForeColor = System.Drawing.Color.White;
            this.githubActions.Location = new System.Drawing.Point(5, 24);
            this.githubActions.Name = "githubActions";
            this.githubActions.Size = new System.Drawing.Size(464, 297);
            this.githubActions.TabIndex = 0;
            // 
            // logGroup
            // 
            this.logGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.logGroup.Controls.Add(this.logActions);
            this.logGroup.ForeColor = System.Drawing.Color.White;
            this.logGroup.Location = new System.Drawing.Point(3, 334);
            this.logGroup.Name = "logGroup";
            this.logGroup.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.logGroup.Size = new System.Drawing.Size(474, 95);
            this.logGroup.TabIndex = 1;
            this.logGroup.TabStop = false;
            this.logGroup.Text = "Diagnostic logs";
            // 
            // logActions
            // 
            this.logActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.logActions.Controls.Add(this.logSettingsLink);
            this.logActions.Controls.Add(this.showLogLink);
            this.logActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.logActions.Location = new System.Drawing.Point(5, 24);
            this.logActions.Name = "logActions";
            this.logActions.Size = new System.Drawing.Size(464, 67);
            this.logActions.TabIndex = 0;
            this.logActions.WrapContents = false;
            // 
            // logSettingsLink
            // 
            this.logSettingsLink.ActiveLinkColor = System.Drawing.Color.White;
            this.logSettingsLink.AutoSize = true;
            this.logSettingsLink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.logSettingsLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.logSettingsLink.Location = new System.Drawing.Point(5, 3);
            this.logSettingsLink.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.logSettingsLink.MaximumSize = new System.Drawing.Size(250, 0);
            this.logSettingsLink.Name = "logSettingsLink";
            this.logSettingsLink.Size = new System.Drawing.Size(89, 20);
            this.logSettingsLink.TabIndex = 0;
            this.logSettingsLink.TabStop = true;
            this.logSettingsLink.Text = "Log settings";
            this.logSettingsLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            // 
            // showLogLink
            // 
            this.showLogLink.ActiveLinkColor = System.Drawing.Color.White;
            this.showLogLink.AutoSize = true;
            this.showLogLink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.showLogLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.showLogLink.Location = new System.Drawing.Point(5, 29);
            this.showLogLink.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.showLogLink.MaximumSize = new System.Drawing.Size(250, 0);
            this.showLogLink.Name = "showLogLink";
            this.showLogLink.Size = new System.Drawing.Size(96, 20);
            this.showLogLink.TabIndex = 1;
            this.showLogLink.TabStop = true;
            this.showLogLink.Text = "Show log file";
            this.showLogLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            // 
            // aboutInfoTab
            // 
            this.aboutInfoTab.AutoScroll = true;
            this.aboutInfoTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.aboutInfoTab.Controls.Add(this.aboutPanel);
            this.aboutInfoTab.Location = new System.Drawing.Point(4, 29);
            this.aboutInfoTab.Name = "aboutInfoTab";
            this.aboutInfoTab.Padding = new System.Windows.Forms.Padding(3);
            this.aboutInfoTab.Size = new System.Drawing.Size(508, 491);
            this.aboutInfoTab.TabIndex = 0;
            this.aboutInfoTab.Text = "About";
            // 
            // aboutPanel
            // 
            this.aboutPanel.AutoSize = true;
            this.aboutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.aboutPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.aboutPanel.ColumnCount = 2;
            this.aboutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.aboutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.aboutPanel.Controls.Add(this.credit, 0, 0);
            this.aboutPanel.Controls.Add(this.coffeeLink, 0, 1);
            this.aboutPanel.Controls.Add(this.versionLabel, 0, 2);
            this.aboutPanel.Controls.Add(this.developerLogo, 1, 0);
            this.aboutPanel.Controls.Add(this.reviewInvitation, 0, 3);
            this.aboutPanel.Controls.Add(this.storeReviewLink, 0, 4);
            this.aboutPanel.Controls.Add(this.openGuideButton, 0, 5);
            this.aboutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.aboutPanel.Location = new System.Drawing.Point(3, 3);
            this.aboutPanel.Margin = new System.Windows.Forms.Padding(4);
            this.aboutPanel.Name = "aboutPanel";
            this.aboutPanel.RowCount = 6;
            this.aboutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.aboutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.aboutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.aboutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.aboutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.aboutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.aboutPanel.Size = new System.Drawing.Size(502, 314);
            this.aboutPanel.TabIndex = 0;
            // 
            // credit
            // 
            this.credit.AutoSize = true;
            this.credit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.credit.Location = new System.Drawing.Point(5, 3);
            this.credit.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.credit.MaximumSize = new System.Drawing.Size(350, 0);
            this.credit.Name = "credit";
            this.credit.Size = new System.Drawing.Size(321, 40);
            this.credit.TabIndex = 0;
            this.credit.Text = "Developed as open source by Brian Kristensen, Vejle Uhrhøj, DK.";
            // 
            // coffeeLink
            // 
            this.coffeeLink.ActiveLinkColor = System.Drawing.Color.White;
            this.coffeeLink.AutoSize = true;
            this.coffeeLink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.coffeeLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.coffeeLink.Location = new System.Drawing.Point(5, 49);
            this.coffeeLink.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.coffeeLink.Name = "coffeeLink";
            this.coffeeLink.Size = new System.Drawing.Size(116, 20);
            this.coffeeLink.TabIndex = 3;
            this.coffeeLink.TabStop = true;
            this.coffeeLink.Text = "Buy me a coffee";
            this.coffeeLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            // 
            // versionLabel
            // 
            this.versionLabel.AutoSize = true;
            this.versionLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.versionLabel.Location = new System.Drawing.Point(5, 75);
            this.versionLabel.Margin = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(34, 20);
            this.versionLabel.TabIndex = 4;
            this.versionLabel.Text = "MIT";
            // 
            // reviewInvitation
            //
            this.reviewInvitation.AutoSize = true;
            this.aboutPanel.SetColumnSpan(this.reviewInvitation, 2);
            this.reviewInvitation.Location = new System.Drawing.Point(5, 113);
            this.reviewInvitation.Margin = new System.Windows.Forms.Padding(5, 15, 5, 3);
            this.reviewInvitation.MaximumSize = new System.Drawing.Size(325, 0);
            this.reviewInvitation.Name = "reviewInvitation";
            this.reviewInvitation.Size = new System.Drawing.Size(325, 80);
            this.reviewInvitation.TabIndex = 5;
            this.reviewInvitation.Text = "I hope Camera Control Studio can help as many people as possible. If you think it could help others, you’re welcome to rate it in Microsoft Store.";
            //
            // storeReviewLink
            //
            this.storeReviewLink.AccessibleName = "Rate the app in Microsoft Store";
            this.storeReviewLink.ActiveLinkColor = System.Drawing.Color.White;
            this.storeReviewLink.AutoSize = true;
            this.aboutPanel.SetColumnSpan(this.storeReviewLink, 2);
            this.storeReviewLink.Font = new System.Drawing.Font("Segoe UI Symbol", 14F);
            this.storeReviewLink.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.storeReviewLink.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.storeReviewLink.Location = new System.Drawing.Point(5, 199);
            this.storeReviewLink.Margin = new System.Windows.Forms.Padding(5, 3, 5, 6);
            this.storeReviewLink.Name = "storeReviewLink";
            this.storeReviewLink.Size = new System.Drawing.Size(152, 32);
            this.storeReviewLink.TabIndex = 6;
            this.storeReviewLink.TabStop = true;
            this.storeReviewLink.Text = "☆ ☆ ☆ ☆ ☆";
            this.storeReviewLink.VisitedLinkColor = System.Drawing.Color.LightSkyBlue;
            //
            // openGuideButton
            // 
            this.openGuideButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.openGuideButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.aboutPanel.SetColumnSpan(this.openGuideButton, 2);
            this.openGuideButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.openGuideButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openGuideButton.ForeColor = System.Drawing.Color.White;
            this.openGuideButton.Location = new System.Drawing.Point(3, 245);
            this.openGuideButton.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);
            this.openGuideButton.MinimumSize = new System.Drawing.Size(0, 60);
            this.openGuideButton.Name = "openGuideButton";
            this.openGuideButton.Primary = false;
            this.openGuideButton.Size = new System.Drawing.Size(496, 64);
            this.openGuideButton.TabIndex = 7;
            this.openGuideButton.Text = "Open guide viewer";
            this.openGuideButton.UseVisualStyleBackColor = false;
            // 
            // developerLogo
            // 
            this.developerLogo.AccessibleName = "BK";
            this.developerLogo.Image = ((System.Drawing.Image)(resources.GetObject("developerLogo.Image")));
            this.developerLogo.Location = new System.Drawing.Point(408, 8);
            this.developerLogo.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.developerLogo.Name = "developerLogo";
            this.aboutPanel.SetRowSpan(this.developerLogo, 3);
            this.developerLogo.Size = new System.Drawing.Size(88, 88);
            this.developerLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.developerLogo.TabIndex = 8;
            this.developerLogo.TabStop = false;
            // 
            // settingsFooter
            // 
            this.settingsFooter.ColumnCount = 2;
            this.settingsFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.settingsFooter.Controls.Add(this.settingsStatus, 0, 0);
            this.settingsFooter.Controls.Add(this.closeSettings, 1, 0);
            this.settingsFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsFooter.Location = new System.Drawing.Point(13, 587);
            this.settingsFooter.Margin = new System.Windows.Forms.Padding(5, 2, 5, 4);
            this.settingsFooter.Name = "settingsFooter";
            this.settingsFooter.RowCount = 1;
            this.settingsFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsFooter.Size = new System.Drawing.Size(544, 39);
            this.settingsFooter.TabIndex = 1;
            // 
            // settingsStatus
            // 
            this.settingsStatus.AutoEllipsis = true;
            this.settingsStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsStatus.ForeColor = System.Drawing.Color.White;
            this.settingsStatus.Location = new System.Drawing.Point(3, 0);
            this.settingsStatus.Name = "settingsStatus";
            this.settingsStatus.Size = new System.Drawing.Size(442, 39);
            this.settingsStatus.TabIndex = 0;
            this.settingsStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // closeSettings
            // 
            this.closeSettings.AccessibleName = "Close";
            this.closeSettings.AutoSize = true;
            this.closeSettings.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.closeSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.closeSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.closeSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeSettings.ForeColor = System.Drawing.Color.White;
            this.closeSettings.Location = new System.Drawing.Point(451, 3);
            this.closeSettings.MinimumSize = new System.Drawing.Size(90, 0);
            this.closeSettings.Name = "closeSettings";
            this.closeSettings.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.closeSettings.Primary = false;
            this.closeSettings.Size = new System.Drawing.Size(90, 33);
            this.closeSettings.TabIndex = 0;
            this.closeSettings.Text = "Close";
            this.closeSettings.UseVisualStyleBackColor = false;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(52)))), ((int)(((byte)(94)))));
            this.ClientSize = new System.Drawing.Size(570, 630);
            this.Controls.Add(this.settingsLayout);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(435, 345);
            this.Name = "SettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Settings for Camera Control Studio";
            this.settingsLayout.ResumeLayout(false);
            this.settingsTabs.ResumeLayout(false);
            this.presetsTab.ResumeLayout(false);
            this.presetCategories.ResumeLayout(false);
            this.permanentPresetsTab.ResumeLayout(false);
            this.permanentPanel.ResumeLayout(false);
            this.permanentActions.ResumeLayout(false);
            this.transitionsTab.ResumeLayout(false);
            this.transitionsTab.PerformLayout();
            this.transitionFields.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.transitionSpeedPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.seconds)).EndInit();
            this.generalTab.ResumeLayout(false);
            this.settingsCategories.ResumeLayout(false);
            this.motionTab.ResumeLayout(false);
            this.motionGroup.ResumeLayout(false);
            this.movementScroll.ResumeLayout(false);
            this.movementScroll.PerformLayout();
            this.generalFields.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.finePanPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panSteps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fastPanSteps)).EndInit();
            this.zoomTab.ResumeLayout(false);
            this.zoomTab.PerformLayout();
            this.zoomFields.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.zoomSteps)).EndInit();
            this.applicationTab.ResumeLayout(false);
            this.applicationScroll.ResumeLayout(false);
            this.applicationScroll.PerformLayout();
            this.applicationFields.ResumeLayout(false);
            this.windowGroup.ResumeLayout(false);
            this.windowFields.ResumeLayout(false);
            this.languageGroup.ResumeLayout(false);
            this.shortcutsGroup.ResumeLayout(false);
            this.shortcutButtons.ResumeLayout(false);
            this.imageTab.ResumeLayout(false);
            this.videoLayout.ResumeLayout(false);
            this.videoLayout.PerformLayout();
            this.videoStatus.ResumeLayout(false);
            this.videoStatus.PerformLayout();
            this.imagePages.ResumeLayout(false);
            this.imagePages.PerformLayout();
            this.imageCategories.ResumeLayout(false);
            this.focusTab.ResumeLayout(false);
            this.focusPanel.ResumeLayout(false);
            this.focusPanel.PerformLayout();
            this.gainControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gainSlider)).EndInit();
            this.exposureControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.exposureSlider)).EndInit();
            this.focusControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.focusSlider)).EndInit();
            this.colourTab.ResumeLayout(false);
            this.colourPanel.ResumeLayout(false);
            this.colourPanel.PerformLayout();
            this.whiteBalanceControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.whiteBalanceSlider)).EndInit();
            this.saturationControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.saturationSlider)).EndInit();
            this.gammaControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gammaSlider)).EndInit();
            this.hueControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.hueSlider)).EndInit();
            this.lightTab.ResumeLayout(false);
            this.lightPanel.ResumeLayout(false);
            this.lightPanel.PerformLayout();
            this.contrastControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.contrastSlider)).EndInit();
            this.brightnessControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.brightnessSlider)).EndInit();
            this.backlightControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.backlightSlider)).EndInit();
            this.sharpnessControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sharpnessSlider)).EndInit();
            this.fieldOfViewTab.ResumeLayout(false);
            this.fieldOfViewTab.PerformLayout();
            this.fieldOfViewFields.ResumeLayout(false);
            this.profilesTab.ResumeLayout(false);
            this.profilesPanel.ResumeLayout(false);
            this.profileActions.ResumeLayout(false);
            this.aboutTab.ResumeLayout(false);
            this.contactCategories.ResumeLayout(false);
            this.contactTab.ResumeLayout(false);
            this.issueGroups.ResumeLayout(false);
            this.reportGroup.ResumeLayout(false);
            this.logGroup.ResumeLayout(false);
            this.logActions.ResumeLayout(false);
            this.logActions.PerformLayout();
            this.aboutInfoTab.ResumeLayout(false);
            this.aboutPanel.ResumeLayout(false);
            this.aboutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.developerLogo)).EndInit();
            this.settingsFooter.ResumeLayout(false);
            this.settingsFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        private TableLayoutPanel settingsLayout;
        private TableLayoutPanel settingsFooter;
        private Label settingsStatus;
        private BlueButton closeSettings;
        internal BlueTabControl settingsTabs;
        internal TabPage generalTab;
        internal TabPage imageTab;
        internal TabPage presetsTab;
        internal BlueTabControl presetCategories;
        internal TabPage permanentPresetsTab;
        internal TabPage transitionsTab;
        internal TableLayoutPanel transitionFields;
        internal TabPage profilesTab;
        internal TabPage aboutTab;
        internal BlueTabControl contactCategories;
        internal TabPage aboutInfoTab;
        internal Panel movementScroll;
        internal TableLayoutPanel generalFields;
        internal MainViewSeparator directionSeparator;
        internal MainViewSeparator cameraButtonSeparator;
        internal TabPage zoomTab;
        internal TableLayoutPanel zoomFields;
        internal TabPage fieldOfViewTab;
        internal TableLayoutPanel fieldOfViewFields;
        internal Label startupFovLabel;
        internal ListBox startupFov;
        internal BlueCheckBox allowFov;
        internal BlueCheckBox adjustFovAtLimits;
        internal Label panStepsLabel;
        internal BlueNumericUpDown panSteps;
        internal Label fastPanStepsLabel;
        internal BlueNumericUpDown fastPanSteps;
        internal Label zoomStepsLabel;
        internal BlueNumericUpDown zoomSteps;
        internal Label secondsLabel;
        internal BlueNumericUpDown seconds;
        internal Label finePanLabel;
        internal BlueNumericUpDown finePanPercent;
        internal BlueCheckBox useTransitionSpeed;
        internal Label transitionSpeedLabel;
        internal BlueNumericUpDown transitionSpeedPercent;
        internal BlueCheckBox reverseX;
        internal BlueCheckBox panWithCameraButton;
        internal BlueCheckBox localMotionShortcuts;
        internal BlueCheckBox doubleClickForCameraSource;
        internal BlueCheckBox reverseY;
        internal BlueCheckBox streamingCheck;
        internal BlueCheckBox alwaysTop;
        internal ComboBox language;
        internal TableLayoutPanel permanentPanel;
        internal ListBox permanentList;
        internal FlowLayoutPanel permanentActions;
        internal BlueButton addPermanent;
        internal BlueButton editPermanent;
        internal BlueButton updatePermanent;
        internal BlueButton deletePermanent;
        internal BlueButton movePermanentUp;
        internal BlueButton movePermanentDown;
        internal TableLayoutPanel profilesPanel;
        internal ListBox profilesList;
        internal FlowLayoutPanel profileActions;
        internal BlueButton newProfile;
        internal BlueButton copyProfile;
        internal BlueButton renameProfile;
        internal Label profileNote;
        internal TableLayoutPanel aboutPanel;
        private PictureBox developerLogo;
        internal Label credit;
        internal LinkLabel coffeeLink;
        internal Label versionLabel;
        private Label reviewInvitation;
        internal LinkLabel storeReviewLink;
        internal BlueTabControl settingsCategories;
        internal TabPage motionTab;
        internal TabPage applicationTab;
        internal BlueGroupBox motionGroup;
        internal Panel applicationScroll;
        internal TableLayoutPanel applicationFields;
        internal BlueGroupBox windowGroup;
        internal BlueGroupBox languageGroup;
        private BlueGroupBox shortcutsGroup;
        private TableLayoutPanel shortcutButtons;
        private BlueButton createDesktopShortcut;
        private BlueButton pinToTaskbar;
        private BlueButton pinToStart;
        internal TableLayoutPanel windowFields;
        internal TableLayoutPanel videoLayout;
        internal FlowLayoutPanel videoStatus;
        internal BlueButton loadVideoControls;
        internal Label noVideoControls;
        internal TableLayoutPanel imagePages;
        internal BlueTabControl imageCategories;
        internal BlueButton resetVideoControls;
        internal TabPage focusTab;
        internal Panel focusPanel;
        internal BlueGroupBox focusControl;
        internal TrackBar focusSlider;
        internal BlueCheckBox focusAutomatic;
        internal BlueGroupBox exposureControl;
        internal TrackBar exposureSlider;
        internal BlueCheckBox exposureAutomatic;
        internal BlueGroupBox gainControl;
        internal TrackBar gainSlider;
        internal BlueCheckBox gainAutomatic;
        internal TabPage colourTab;
        internal Panel colourPanel;
        internal BlueGroupBox hueControl;
        internal TrackBar hueSlider;
        internal BlueCheckBox hueAutomatic;
        internal BlueGroupBox gammaControl;
        internal TrackBar gammaSlider;
        internal BlueCheckBox gammaAutomatic;
        internal BlueGroupBox saturationControl;
        internal TrackBar saturationSlider;
        internal BlueCheckBox saturationAutomatic;
        internal BlueGroupBox whiteBalanceControl;
        internal TrackBar whiteBalanceSlider;
        internal BlueCheckBox whiteBalanceAutomatic;
        internal TabPage lightTab;
        internal Panel lightPanel;
        internal BlueGroupBox sharpnessControl;
        internal TrackBar sharpnessSlider;
        internal BlueCheckBox sharpnessAutomatic;
        internal BlueGroupBox backlightControl;
        internal TrackBar backlightSlider;
        internal BlueCheckBox backlightAutomatic;
        internal BlueGroupBox brightnessControl;
        internal TrackBar brightnessSlider;
        internal BlueCheckBox brightnessAutomatic;
        internal BlueGroupBox contrastControl;
        internal TrackBar contrastSlider;
        internal BlueCheckBox contrastAutomatic;
        internal TabPage contactTab;
        internal FlowLayoutPanel issueGroups;
        internal BlueGroupBox logGroup;
        internal BlueGroupBox reportGroup;
        internal GitHubActions githubActions;
        internal FlowLayoutPanel logActions;
        internal LinkLabel logSettingsLink;
        internal LinkLabel showLogLink;
        internal BlueButton openGuideButton;
    }
}
