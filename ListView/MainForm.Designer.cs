namespace ListView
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
            ListViewItem listViewItem1 = new ListViewItem("Мої файли");
            ListViewItem listViewItem2 = new ListViewItem("Документи");
            myListView = new System.Windows.Forms.ListView();
            label1 = new Label();
            btnAdd = new Button();
            cbDrivers = new ComboBox();
            SuspendLayout();
            // 
            // myListView
            // 
            myListView.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2 });
            myListView.Location = new Point(12, 112);
            myListView.Name = "myListView";
            myListView.Size = new Size(813, 470);
            myListView.TabIndex = 0;
            myListView.UseCompatibleStateImageBehavior = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(266, 31);
            label1.Name = "label1";
            label1.Size = new Size(292, 45);
            label1.TabIndex = 1;
            label1.Text = "Файлова система";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 31);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(157, 45);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // cbDrivers
            // 
            cbDrivers.FormattingEnabled = true;
            cbDrivers.Location = new Point(582, 31);
            cbDrivers.Name = "cbDrivers";
            cbDrivers.Size = new Size(243, 33);
            cbDrivers.TabIndex = 3;
            cbDrivers.SelectedIndexChanged += cbDrivers_SelectedIndexChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 594);
            Controls.Add(cbDrivers);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Controls.Add(myListView);
            Name = "MainForm";
            Text = "Відображення";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListView myListView;
        private Label label1;
        private Button btnAdd;
        private ComboBox cbDrivers;
    }
}
