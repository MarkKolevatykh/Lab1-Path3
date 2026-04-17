namespace PhoneDB
{
    partial class MainForm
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
            LastnameLabel = new Label();
            NameLabel = new Label();
            PatronymicLabel = new Label();
            StreetLabel = new Label();
            HouseLabel = new Label();
            FlatLabel = new Label();
            PhoneLabel = new Label();
            LastnameTextBox = new TextBox();
            NameTextBox = new TextBox();
            PatronymicTextBox = new TextBox();
            StreetTextBox = new TextBox();
            PhoneTextBox = new TextBox();
            HouseNumericUpDown = new NumericUpDown();
            FlatNumericUpDown = new NumericUpDown();
            PreviousButton = new Button();
            NextButton = new Button();
            statusStrip1 = new StatusStrip();
            Quantity_ToolStripStatusLabel = new ToolStripStatusLabel();
            QuantityToolStripStatusLabel = new ToolStripStatusLabel();
            Number_ToolStripStatusLabel = new ToolStripStatusLabel();
            NumberToolStripStatusLabel = new ToolStripStatusLabel();
            MainMenuStrip = new MenuStrip();
            абонентToolStripMenuItem = new ToolStripMenuItem();
            добавитьToolStripMenuItem = new ToolStripMenuItem();
            изменитьToolStripMenuItem = new ToolStripMenuItem();
            удалитьToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)HouseNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FlatNumericUpDown).BeginInit();
            statusStrip1.SuspendLayout();
            MainMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // LastnameLabel
            // 
            LastnameLabel.AutoSize = true;
            LastnameLabel.Font = new Font("Segoe UI", 12F);
            LastnameLabel.Location = new Point(32, 39);
            LastnameLabel.Name = "LastnameLabel";
            LastnameLabel.Size = new Size(113, 32);
            LastnameLabel.TabIndex = 0;
            LastnameLabel.Text = "Фамилия";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Font = new Font("Segoe UI", 12F);
            NameLabel.Location = new Point(32, 93);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(61, 32);
            NameLabel.TabIndex = 1;
            NameLabel.Text = "Имя";
            // 
            // PatronymicLabel
            // 
            PatronymicLabel.AutoSize = true;
            PatronymicLabel.Font = new Font("Segoe UI", 12F);
            PatronymicLabel.Location = new Point(32, 147);
            PatronymicLabel.Name = "PatronymicLabel";
            PatronymicLabel.Size = new Size(117, 32);
            PatronymicLabel.TabIndex = 2;
            PatronymicLabel.Text = "Отчество";
            // 
            // StreetLabel
            // 
            StreetLabel.AutoSize = true;
            StreetLabel.Font = new Font("Segoe UI", 12F);
            StreetLabel.Location = new Point(32, 203);
            StreetLabel.Name = "StreetLabel";
            StreetLabel.Size = new Size(81, 32);
            StreetLabel.TabIndex = 3;
            StreetLabel.Text = "Улица";
            // 
            // HouseLabel
            // 
            HouseLabel.AutoSize = true;
            HouseLabel.Font = new Font("Segoe UI", 12F);
            HouseLabel.Location = new Point(32, 261);
            HouseLabel.Name = "HouseLabel";
            HouseLabel.Size = new Size(62, 32);
            HouseLabel.TabIndex = 4;
            HouseLabel.Text = "Дом";
            // 
            // FlatLabel
            // 
            FlatLabel.AutoSize = true;
            FlatLabel.Font = new Font("Segoe UI", 12F);
            FlatLabel.Location = new Point(32, 322);
            FlatLabel.Name = "FlatLabel";
            FlatLabel.Size = new Size(117, 32);
            FlatLabel.TabIndex = 5;
            FlatLabel.Text = "Квартира";
            // 
            // PhoneLabel
            // 
            PhoneLabel.AutoSize = true;
            PhoneLabel.Font = new Font("Segoe UI", 12F);
            PhoneLabel.Location = new Point(32, 380);
            PhoneLabel.Name = "PhoneLabel";
            PhoneLabel.Size = new Size(110, 32);
            PhoneLabel.TabIndex = 6;
            PhoneLabel.Text = "Телефон";
            // 
            // LastnameTextBox
            // 
            LastnameTextBox.Enabled = false;
            LastnameTextBox.Font = new Font("Segoe UI", 12F);
            LastnameTextBox.Location = new Point(173, 36);
            LastnameTextBox.Name = "LastnameTextBox";
            LastnameTextBox.Size = new Size(257, 39);
            LastnameTextBox.TabIndex = 2;
            // 
            // NameTextBox
            // 
            NameTextBox.Enabled = false;
            NameTextBox.Font = new Font("Segoe UI", 12F);
            NameTextBox.Location = new Point(173, 90);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(257, 39);
            NameTextBox.TabIndex = 3;
            // 
            // PatronymicTextBox
            // 
            PatronymicTextBox.Enabled = false;
            PatronymicTextBox.Font = new Font("Segoe UI", 12F);
            PatronymicTextBox.Location = new Point(173, 147);
            PatronymicTextBox.Name = "PatronymicTextBox";
            PatronymicTextBox.Size = new Size(257, 39);
            PatronymicTextBox.TabIndex = 4;
            // 
            // StreetTextBox
            // 
            StreetTextBox.Enabled = false;
            StreetTextBox.Font = new Font("Segoe UI", 12F);
            StreetTextBox.Location = new Point(173, 203);
            StreetTextBox.Name = "StreetTextBox";
            StreetTextBox.Size = new Size(257, 39);
            StreetTextBox.TabIndex = 5;
            // 
            // PhoneTextBox
            // 
            PhoneTextBox.Enabled = false;
            PhoneTextBox.Font = new Font("Segoe UI", 12F);
            PhoneTextBox.Location = new Point(173, 383);
            PhoneTextBox.Name = "PhoneTextBox";
            PhoneTextBox.Size = new Size(257, 39);
            PhoneTextBox.TabIndex = 8;
            // 
            // HouseNumericUpDown
            // 
            HouseNumericUpDown.Enabled = false;
            HouseNumericUpDown.Font = new Font("Segoe UI", 12F);
            HouseNumericUpDown.Location = new Point(173, 262);
            HouseNumericUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            HouseNumericUpDown.Name = "HouseNumericUpDown";
            HouseNumericUpDown.Size = new Size(257, 39);
            HouseNumericUpDown.TabIndex = 6;
            // 
            // FlatNumericUpDown
            // 
            FlatNumericUpDown.Enabled = false;
            FlatNumericUpDown.Font = new Font("Segoe UI", 12F);
            FlatNumericUpDown.Location = new Point(173, 322);
            FlatNumericUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            FlatNumericUpDown.Name = "FlatNumericUpDown";
            FlatNumericUpDown.Size = new Size(257, 39);
            FlatNumericUpDown.TabIndex = 7;
            // 
            // PreviousButton
            // 
            PreviousButton.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            PreviousButton.Location = new Point(147, 463);
            PreviousButton.Name = "PreviousButton";
            PreviousButton.Size = new Size(75, 45);
            PreviousButton.TabIndex = 0;
            PreviousButton.Text = "<";
            PreviousButton.UseVisualStyleBackColor = true;
            PreviousButton.Click += PreviousButton_Click;
            // 
            // NextButton
            // 
            NextButton.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            NextButton.Location = new Point(228, 463);
            NextButton.Name = "NextButton";
            NextButton.Size = new Size(75, 45);
            NextButton.TabIndex = 1;
            NextButton.Text = ">";
            NextButton.UseVisualStyleBackColor = true;
            NextButton.Click += NextButton_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { Quantity_ToolStripStatusLabel, QuantityToolStripStatusLabel, Number_ToolStripStatusLabel, NumberToolStripStatusLabel });
            statusStrip1.Location = new Point(0, 548);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(456, 36);
            statusStrip1.TabIndex = 16;
            statusStrip1.Text = "statusStrip1";
            // 
            // Quantity_ToolStripStatusLabel
            // 
            Quantity_ToolStripStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            Quantity_ToolStripStatusLabel.BorderStyle = Border3DStyle.SunkenOuter;
            Quantity_ToolStripStatusLabel.Name = "Quantity_ToolStripStatusLabel";
            Quantity_ToolStripStatusLabel.Size = new Size(180, 29);
            Quantity_ToolStripStatusLabel.Text = "Количество записей";
            // 
            // QuantityToolStripStatusLabel
            // 
            QuantityToolStripStatusLabel.AutoSize = false;
            QuantityToolStripStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            QuantityToolStripStatusLabel.BorderStyle = Border3DStyle.SunkenOuter;
            QuantityToolStripStatusLabel.Name = "QuantityToolStripStatusLabel";
            QuantityToolStripStatusLabel.Size = new Size(30, 29);
            QuantityToolStripStatusLabel.Text = "0";
            // 
            // Number_ToolStripStatusLabel
            // 
            Number_ToolStripStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            Number_ToolStripStatusLabel.BorderStyle = Border3DStyle.SunkenOuter;
            Number_ToolStripStatusLabel.Name = "Number_ToolStripStatusLabel";
            Number_ToolStripStatusLabel.Size = new Size(133, 29);
            Number_ToolStripStatusLabel.Text = "Номер записи";
            // 
            // NumberToolStripStatusLabel
            // 
            NumberToolStripStatusLabel.AutoSize = false;
            NumberToolStripStatusLabel.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            NumberToolStripStatusLabel.BorderStyle = Border3DStyle.SunkenOuter;
            NumberToolStripStatusLabel.Name = "NumberToolStripStatusLabel";
            NumberToolStripStatusLabel.Size = new Size(30, 29);
            NumberToolStripStatusLabel.Text = "0";
            // 
            // MainMenuStrip
            // 
            MainMenuStrip.ImageScalingSize = new Size(24, 24);
            MainMenuStrip.Items.AddRange(new ToolStripItem[] { абонентToolStripMenuItem });
            MainMenuStrip.Location = new Point(0, 0);
            MainMenuStrip.Name = "MainMenuStrip";
            MainMenuStrip.Size = new Size(456, 33);
            MainMenuStrip.TabIndex = 17;
            MainMenuStrip.Text = "menuStrip1";
            // 
            // абонентToolStripMenuItem
            // 
            абонентToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добавитьToolStripMenuItem, изменитьToolStripMenuItem, удалитьToolStripMenuItem });
            абонентToolStripMenuItem.Name = "абонентToolStripMenuItem";
            абонентToolStripMenuItem.Size = new Size(97, 29);
            абонентToolStripMenuItem.Text = "Абонент";
            // 
            // добавитьToolStripMenuItem
            // 
            добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            добавитьToolStripMenuItem.Size = new Size(270, 34);
            добавитьToolStripMenuItem.Text = "Добавить";
            добавитьToolStripMenuItem.Click += добавитьToolStripMenuItem_Click;
            // 
            // изменитьToolStripMenuItem
            // 
            изменитьToolStripMenuItem.Name = "изменитьToolStripMenuItem";
            изменитьToolStripMenuItem.Size = new Size(270, 34);
            изменитьToolStripMenuItem.Text = "Изменить";
            изменитьToolStripMenuItem.Click += изменитьToolStripMenuItem_Click;
            // 
            // удалитьToolStripMenuItem
            // 
            удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            удалитьToolStripMenuItem.Size = new Size(270, 34);
            удалитьToolStripMenuItem.Text = "Удалить";
            удалитьToolStripMenuItem.Click += удалитьToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 584);
            Controls.Add(statusStrip1);
            Controls.Add(MainMenuStrip);
            Controls.Add(NextButton);
            Controls.Add(PreviousButton);
            Controls.Add(FlatNumericUpDown);
            Controls.Add(HouseNumericUpDown);
            Controls.Add(PhoneTextBox);
            Controls.Add(StreetTextBox);
            Controls.Add(PatronymicTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(LastnameTextBox);
            Controls.Add(PhoneLabel);
            Controls.Add(FlatLabel);
            Controls.Add(HouseLabel);
            Controls.Add(StreetLabel);
            Controls.Add(PatronymicLabel);
            Controls.Add(NameLabel);
            Controls.Add(LastnameLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Телефонный справочник";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)HouseNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)FlatNumericUpDown).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            MainMenuStrip.ResumeLayout(false);
            MainMenuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LastnameLabel;
        private Label NameLabel;
        private Label PatronymicLabel;
        private Label StreetLabel;
        private Label HouseLabel;
        private Label FlatLabel;
        private Label PhoneLabel;
        private TextBox LastnameTextBox;
        private TextBox NameTextBox;
        private TextBox PatronymicTextBox;
        private TextBox StreetTextBox;
        private TextBox PhoneTextBox;
        private NumericUpDown HouseNumericUpDown;
        private NumericUpDown FlatNumericUpDown;
        private Button PreviousButton;
        private Button NextButton;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel Quantity_ToolStripStatusLabel;
        private ToolStripStatusLabel QuantityToolStripStatusLabel;
        private ToolStripStatusLabel Number_ToolStripStatusLabel;
        private ToolStripStatusLabel NumberToolStripStatusLabel;
        private MenuStrip MainMenuStrip;
        private ToolStripMenuItem абонентToolStripMenuItem;
        private ToolStripMenuItem добавитьToolStripMenuItem;
        private ToolStripMenuItem изменитьToolStripMenuItem;
        private ToolStripMenuItem удалитьToolStripMenuItem;
    }
}
