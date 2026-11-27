namespace RestaurantProxy
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpOrder = new System.Windows.Forms.GroupBox();
            this.lblTable = new System.Windows.Forms.Label();
            this.numTable = new System.Windows.Forms.NumericUpDown();
            this.lblDish = new System.Windows.Forms.Label();
            this.cmbDish = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.numCount = new System.Windows.Forms.NumericUpDown();
            this.btnOrder = new System.Windows.Forms.Button();
            this.lblKitchen = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblLog = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.grpOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
            this.SuspendLayout();
            this.grpOrder.Location = new System.Drawing.Point(12, 12);
            this.grpOrder.Name = "grpOrder";
            this.grpOrder.Size = new System.Drawing.Size(300, 172);
            this.grpOrder.TabStop = false;
            this.grpOrder.Text = "Нове замовлення";
            this.lblTable.Location = new System.Drawing.Point(15, 30);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(120, 20);
            this.lblTable.Text = "Столик (1-20):";
            this.numTable.Location = new System.Drawing.Point(145, 27);
            this.numTable.Name = "numTable";
            this.numTable.Size = new System.Drawing.Size(70, 23);
            this.numTable.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numTable.TabIndex = 0;
            this.numTable.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.lblDish.Location = new System.Drawing.Point(15, 64);
            this.lblDish.Name = "lblDish";
            this.lblDish.Size = new System.Drawing.Size(120, 20);
            this.lblDish.Text = "Страва:";
            this.cmbDish.Location = new System.Drawing.Point(145, 60);
            this.cmbDish.Name = "cmbDish";
            this.cmbDish.Size = new System.Drawing.Size(140, 23);
            this.cmbDish.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDish.TabIndex = 1;
            this.lblCount.Location = new System.Drawing.Point(15, 98);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(125, 20);
            this.lblCount.Text = "Кількість (1-10):";
            this.numCount.Location = new System.Drawing.Point(145, 95);
            this.numCount.Name = "numCount";
            this.numCount.Size = new System.Drawing.Size(70, 23);
            this.numCount.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numCount.TabIndex = 2;
            this.numCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.btnOrder.Location = new System.Drawing.Point(15, 130);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(270, 30);
            this.btnOrder.TabIndex = 3;
            this.btnOrder.Text = "Замовити";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            this.lblKitchen.Location = new System.Drawing.Point(330, 20);
            this.lblKitchen.Name = "lblKitchen";
            this.lblKitchen.Size = new System.Drawing.Size(298, 24);
            this.lblKitchen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(330, 52);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(298, 24);
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(330, 90);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(298, 90);
            this.lblResult.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblLog.Location = new System.Drawing.Point(12, 194);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(300, 20);
            this.lblLog.Text = "Журнал проксі:";
            this.lstLog.Location = new System.Drawing.Point(12, 216);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(616, 214);
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.ItemHeight = 15;
            this.lstLog.TabIndex = 4;
            this.grpOrder.Controls.Add(this.lblTable);
            this.grpOrder.Controls.Add(this.numTable);
            this.grpOrder.Controls.Add(this.lblDish);
            this.grpOrder.Controls.Add(this.cmbDish);
            this.grpOrder.Controls.Add(this.lblCount);
            this.grpOrder.Controls.Add(this.numCount);
            this.grpOrder.Controls.Add(this.btnOrder);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 442);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblKitchen);
            this.Controls.Add(this.grpOrder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Proxy: замовлення в ресторані";
            this.grpOrder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpOrder;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.NumericUpDown numTable;
        private System.Windows.Forms.Label lblDish;
        private System.Windows.Forms.ComboBox cmbDish;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Label lblKitchen;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ListBox lstLog;
    }
}
