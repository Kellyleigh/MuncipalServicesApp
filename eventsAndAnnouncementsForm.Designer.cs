namespace MuncipalServicesApp_ST10088764_PROG7312
{
    partial class eventsAndAnnouncementsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(eventsAndAnnouncementsForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new System.Windows.Forms.Label();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.cbEACategory = new System.Windows.Forms.ComboBox();
            this.lblEACategory = new System.Windows.Forms.Label();
            this.dpEAStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEAStartDate = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvEventsAndAnnouncements = new System.Windows.Forms.DataGridView();
            this.rtbRecommendations = new System.Windows.Forms.RichTextBox();
            this.dpEAEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblEAEndDate = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventsAndAnnouncements)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("Mongolian Baiti", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.Black;
            this.lblHeading.Location = new System.Drawing.Point(12, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(971, 50);
            this.lblHeading.TabIndex = 28;
            this.lblHeading.Text = "LOCAL EVENTS AND ANNOUNCEMENTS";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMenu
            // 
            this.btnMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMenu.Font = new System.Drawing.Font("Mongolian Baiti", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.ForeColor = System.Drawing.Color.Black;
            this.btnMenu.Location = new System.Drawing.Point(741, 550);
            this.btnMenu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(231, 54);
            this.btnMenu.TabIndex = 41;
            this.btnMenu.Text = "MAIN MENU";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Mongolian Baiti", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Black;
            this.btnExit.Location = new System.Drawing.Point(10, 548);
            this.btnExit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(131, 54);
            this.btnExit.TabIndex = 42;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // cbEACategory
            // 
            this.cbEACategory.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbEACategory.ForeColor = System.Drawing.Color.Black;
            this.cbEACategory.FormattingEnabled = true;
            this.cbEACategory.Items.AddRange(new object[] {
            "All Events & Announcements",
            "Community",
            "Fashion",
            "Food",
            "Important",
            "Music and Art",
            "Technology"});
            this.cbEACategory.Location = new System.Drawing.Point(10, 97);
            this.cbEACategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbEACategory.Name = "cbEACategory";
            this.cbEACategory.Size = new System.Drawing.Size(225, 31);
            this.cbEACategory.TabIndex = 43;
            // 
            // lblEACategory
            // 
            this.lblEACategory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEACategory.AutoSize = true;
            this.lblEACategory.BackColor = System.Drawing.Color.Transparent;
            this.lblEACategory.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEACategory.Location = new System.Drawing.Point(6, 72);
            this.lblEACategory.Name = "lblEACategory";
            this.lblEACategory.Size = new System.Drawing.Size(164, 23);
            this.lblEACategory.TabIndex = 44;
            this.lblEACategory.Text = "Select a Category:";
            // 
            // dpEAStartDate
            // 
            this.dpEAStartDate.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpEAStartDate.Location = new System.Drawing.Point(498, 96);
            this.dpEAStartDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dpEAStartDate.Name = "dpEAStartDate";
            this.dpEAStartDate.Size = new System.Drawing.Size(221, 32);
            this.dpEAStartDate.TabIndex = 45;
            // 
            // lblEAStartDate
            // 
            this.lblEAStartDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEAStartDate.AutoSize = true;
            this.lblEAStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lblEAStartDate.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEAStartDate.Location = new System.Drawing.Point(256, 71);
            this.lblEAStartDate.Name = "lblEAStartDate";
            this.lblEAStartDate.Size = new System.Drawing.Size(170, 23);
            this.lblEAStartDate.TabIndex = 46;
            this.lblEAStartDate.Text = "Select a Start Date:";
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnSearch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSearch.BackgroundImage")));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearch.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(741, 90);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(152, 41);
            this.btnSearch.TabIndex = 47;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvEventsAndAnnouncements
            // 
            this.dgvEventsAndAnnouncements.AllowUserToAddRows = false;
            this.dgvEventsAndAnnouncements.AllowUserToDeleteRows = false;
            this.dgvEventsAndAnnouncements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEventsAndAnnouncements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvEventsAndAnnouncements.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvEventsAndAnnouncements.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEventsAndAnnouncements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvEventsAndAnnouncements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEventsAndAnnouncements.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgvEventsAndAnnouncements.GridColor = System.Drawing.Color.White;
            this.dgvEventsAndAnnouncements.Location = new System.Drawing.Point(10, 134);
            this.dgvEventsAndAnnouncements.Margin = new System.Windows.Forms.Padding(4);
            this.dgvEventsAndAnnouncements.Name = "dgvEventsAndAnnouncements";
            this.dgvEventsAndAnnouncements.ReadOnly = true;
            this.dgvEventsAndAnnouncements.RightToLeft = System.Windows.Forms.RightToLeft.No;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEventsAndAnnouncements.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvEventsAndAnnouncements.RowTemplate.Height = 24;
            this.dgvEventsAndAnnouncements.Size = new System.Drawing.Size(724, 406);
            this.dgvEventsAndAnnouncements.TabIndex = 48;
            // 
            // rtbRecommendations
            // 
            this.rtbRecommendations.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbRecommendations.Cursor = System.Windows.Forms.Cursors.No;
            this.rtbRecommendations.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbRecommendations.Location = new System.Drawing.Point(741, 134);
            this.rtbRecommendations.Name = "rtbRecommendations";
            this.rtbRecommendations.ReadOnly = true;
            this.rtbRecommendations.Size = new System.Drawing.Size(231, 406);
            this.rtbRecommendations.TabIndex = 49;
            this.rtbRecommendations.Text = "";
            // 
            // dpEAEndDate
            // 
            this.dpEAEndDate.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpEAEndDate.Location = new System.Drawing.Point(260, 96);
            this.dpEAEndDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dpEAEndDate.Name = "dpEAEndDate";
            this.dpEAEndDate.Size = new System.Drawing.Size(219, 32);
            this.dpEAEndDate.TabIndex = 50;
            // 
            // lblEAEndDate
            // 
            this.lblEAEndDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEAEndDate.AutoSize = true;
            this.lblEAEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lblEAEndDate.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEAEndDate.Location = new System.Drawing.Point(494, 72);
            this.lblEAEndDate.Name = "lblEAEndDate";
            this.lblEAEndDate.Size = new System.Drawing.Size(165, 23);
            this.lblEAEndDate.TabIndex = 51;
            this.lblEAEndDate.Text = "Select a End Date:";
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.BackColor = System.Drawing.Color.Transparent;
            this.btnReset.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnReset.BackgroundImage")));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReset.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(899, 97);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(73, 34);
            this.btnReset.TabIndex = 52;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // eventsAndAnnouncementsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lblEAEndDate);
            this.Controls.Add(this.dpEAEndDate);
            this.Controls.Add(this.rtbRecommendations);
            this.Controls.Add(this.dgvEventsAndAnnouncements);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblEAStartDate);
            this.Controls.Add(this.dpEAStartDate);
            this.Controls.Add(this.lblEACategory);
            this.Controls.Add(this.cbEACategory);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "eventsAndAnnouncementsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Muncipal Services";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEventsAndAnnouncements)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ComboBox cbEACategory;
        private System.Windows.Forms.Label lblEACategory;
        private System.Windows.Forms.DateTimePicker dpEAStartDate;
        private System.Windows.Forms.Label lblEAStartDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvEventsAndAnnouncements;
        private System.Windows.Forms.RichTextBox rtbRecommendations;
        private System.Windows.Forms.DateTimePicker dpEAEndDate;
        private System.Windows.Forms.Label lblEAEndDate;
        private System.Windows.Forms.Button btnReset;
    }
}