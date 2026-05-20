namespace ShoeStore1
{
    partial class Tovar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tovar));
            this.pTop = new System.Windows.Forms.Panel();
            this.pTools = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblSurplus = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.flTovar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOrders = new System.Windows.Forms.Button();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.ComboBoxSurplus = new System.Windows.Forms.ComboBox();
            this.ComboBoxSupplier = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.pTop.SuspendLayout();
            this.pTools.SuspendLayout();
            this.SuspendLayout();
            // 
            // pTop
            // 
            this.pTop.BackColor = System.Drawing.SystemColors.Control;
            this.pTop.Controls.Add(this.lblUser);
            this.pTop.Controls.Add(this.btnLogout);
            this.pTop.Controls.Add(this.label1);
            this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTop.Location = new System.Drawing.Point(0, 0);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(1057, 53);
            this.pTop.TabIndex = 0;
            // 
            // pTools
            // 
            this.pTools.BackColor = System.Drawing.SystemColors.Control;
            this.pTools.Controls.Add(this.ComboBoxSupplier);
            this.pTools.Controls.Add(this.ComboBoxSurplus);
            this.pTools.Controls.Add(this.textBoxSearch);
            this.pTools.Controls.Add(this.btnAddProduct);
            this.pTools.Controls.Add(this.btnOrders);
            this.pTools.Controls.Add(this.lblSurplus);
            this.pTools.Controls.Add(this.lblSupplier);
            this.pTools.Controls.Add(this.lblSearch);
            this.pTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pTools.Location = new System.Drawing.Point(0, 53);
            this.pTools.Name = "pTools";
            this.pTools.Size = new System.Drawing.Size(1057, 388);
            this.pTools.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Список товаров ";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSearch.Location = new System.Drawing.Point(28, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(58, 20);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Поиск";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSupplier.Location = new System.Drawing.Point(228, 19);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(97, 20);
            this.lblSupplier.TabIndex = 1;
            this.lblSupplier.Text = "Поставщик";
            // 
            // lblSurplus
            // 
            this.lblSurplus.AutoSize = true;
            this.lblSurplus.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSurplus.Location = new System.Drawing.Point(497, 19);
            this.lblSurplus.Name = "lblSurplus";
            this.lblSurplus.Size = new System.Drawing.Size(77, 20);
            this.lblSurplus.TabIndex = 2;
            this.lblSurplus.Text = "Остаток ";
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(913, 13);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(132, 34);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Выход";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddProduct.Location = new System.Drawing.Point(745, 13);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(162, 34);
            this.btnAddProduct.TabIndex = 2;
            this.btnAddProduct.Text = "Добавить товар ";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.Tovar_Load);
            // 
            // flTovar
            // 
            this.flTovar.BackColor = System.Drawing.SystemColors.Control;
            this.flTovar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flTovar.Location = new System.Drawing.Point(0, 115);
            this.flTovar.Name = "flTovar";
            this.flTovar.Size = new System.Drawing.Size(1057, 326);
            this.flTovar.TabIndex = 2;
            // 
            // btnOrders
            // 
            this.btnOrders.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOrders.Location = new System.Drawing.Point(913, 13);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Size = new System.Drawing.Size(132, 33);
            this.btnOrders.TabIndex = 3;
            this.btnOrders.Text = "Заказы ";
            this.btnOrders.UseVisualStyleBackColor = true;
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxSearch.Location = new System.Drawing.Point(92, 16);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(121, 28);
            this.textBoxSearch.TabIndex = 4;
            // 
            // ComboBoxSurplus
            // 
            this.ComboBoxSurplus.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ComboBoxSurplus.FormattingEnabled = true;
            this.ComboBoxSurplus.Location = new System.Drawing.Point(580, 16);
            this.ComboBoxSurplus.Name = "ComboBoxSurplus";
            this.ComboBoxSurplus.Size = new System.Drawing.Size(141, 28);
            this.ComboBoxSurplus.TabIndex = 5;
            // 
            // ComboBoxSupplier
            // 
            this.ComboBoxSupplier.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ComboBoxSupplier.FormattingEnabled = true;
            this.ComboBoxSupplier.Location = new System.Drawing.Point(331, 16);
            this.ComboBoxSupplier.Name = "ComboBoxSupplier";
            this.ComboBoxSupplier.Size = new System.Drawing.Size(149, 28);
            this.ComboBoxSupplier.TabIndex = 6;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUser.Location = new System.Drawing.Point(644, 20);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(118, 20);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Пользователь:";
            // 
            // Tovar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1057, 441);
            this.Controls.Add(this.flTovar);
            this.Controls.Add(this.pTools);
            this.Controls.Add(this.pTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Tovar";
            this.Text = "Список товаров ";
            this.pTop.ResumeLayout(false);
            this.pTop.PerformLayout();
            this.pTools.ResumeLayout(false);
            this.pTools.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.Panel pTools;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ComboBoxSurplus;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Label lblSurplus;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.FlowLayoutPanel flTovar;
        private System.Windows.Forms.ComboBox ComboBoxSupplier;
        private System.Windows.Forms.Label lblUser;
    }
}