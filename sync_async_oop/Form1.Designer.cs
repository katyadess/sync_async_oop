namespace sync_async_oop
{
    partial class Form1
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
            btnRunSync = new Button();
            txtResults = new Label();
            asyncResults = new Label();
            SuspendLayout();
            // 
            // btnRunSync
            // 
            btnRunSync.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnRunSync.Location = new Point(314, 57);
            btnRunSync.Name = "btnRunSync";
            btnRunSync.Size = new Size(167, 65);
            btnRunSync.TabIndex = 0;
            btnRunSync.Text = "Run Program";
            btnRunSync.UseVisualStyleBackColor = true;
            btnRunSync.Click += btnRunSync_Click;
            // 
            // txtResults
            // 
            txtResults.AutoSize = true;
            txtResults.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtResults.Location = new Point(65, 216);
            txtResults.Name = "txtResults";
            txtResults.Size = new Size(113, 28);
            txtResults.TabIndex = 2;
            txtResults.Text = "Sync results";
            // 
            // asyncResults
            // 
            asyncResults.AutoSize = true;
            asyncResults.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            asyncResults.Location = new Point(65, 322);
            asyncResults.Name = "asyncResults";
            asyncResults.Size = new Size(117, 28);
            asyncResults.TabIndex = 3;
            asyncResults.Text = "Async esults";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(asyncResults);
            Controls.Add(txtResults);
            Controls.Add(btnRunSync);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRunSync;
        private Label txtResults;
        private Label asyncResults;
    }
}
