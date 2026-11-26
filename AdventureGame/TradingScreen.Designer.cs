namespace SuperAdventure
{
    partial class TradingScreen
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
            lblMyItems = new Label();
            lblVendorItems = new Label();
            dgvMyItems = new DataGridView();
            dgvVendorItems = new DataGridView();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMyItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVendorItems).BeginInit();
            SuspendLayout();
            // 
            // lblMyItems
            // 
            lblMyItems.AutoSize = true;
            lblMyItems.Location = new Point(99, 13);
            lblMyItems.Name = "lblMyItems";
            lblMyItems.Size = new Size(77, 15);
            lblMyItems.TabIndex = 0;
            lblMyItems.Text = "My Inventory";
            lblMyItems.Click += label1_Click;
            // 
            // lblVendorItems
            // 
            lblVendorItems.AutoSize = true;
            lblVendorItems.Location = new Point(349, 13);
            lblVendorItems.Name = "lblVendorItems";
            lblVendorItems.Size = new Size(105, 15);
            lblVendorItems.TabIndex = 1;
            lblVendorItems.Text = "Vendor's Inventory";
            // 
            // dgvMyItems
            // 
            dgvMyItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyItems.Location = new Point(13, 43);
            dgvMyItems.Name = "dgvMyItems";
            dgvMyItems.Size = new Size(240, 216);
            dgvMyItems.TabIndex = 2;
            // 
            // dgvVendorItems
            // 
            dgvVendorItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVendorItems.Location = new Point(276, 43);
            dgvVendorItems.Name = "dgvVendorItems";
            dgvVendorItems.Size = new Size(240, 216);
            dgvVendorItems.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(441, 274);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // TradingScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 310);
            Controls.Add(btnClose);
            Controls.Add(dgvVendorItems);
            Controls.Add(dgvMyItems);
            Controls.Add(lblVendorItems);
            Controls.Add(lblMyItems);
            Name = "TradingScreen";
            Text = "Trade";
            Load += TradingScreen_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMyItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVendorItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMyItems;
        private Label lblVendorItems;
        private DataGridView dgvMyItems;
        private DataGridView dgvVendorItems;
        private Button btnClose;
    }
}