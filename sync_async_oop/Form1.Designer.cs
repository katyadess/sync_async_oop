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
            btnRunAsync = new Button();
            txtResults = new Label();
            SuspendLayout();
            // 
            // btnRunSync
            // 
            btnRunSync.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnRunSync.Location = new Point(94, 68);
            btnRunSync.Name = "btnRunSync";
            btnRunSync.Size = new Size(167, 65);
            btnRunSync.TabIndex = 0;
            btnRunSync.Text = "Run Sync";
            btnRunSync.UseVisualStyleBackColor = true;
            btnRunSync.Click += btnRunSync_Click;
            // 
            // btnRunAsync
            // 
            btnRunAsync.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnRunAsync.Location = new Point(529, 68);
            btnRunAsync.Name = "btnRunAsync";
            btnRunAsync.Size = new Size(167, 65);
            btnRunAsync.TabIndex = 1;
            btnRunAsync.Text = "Run Async";
            btnRunAsync.UseVisualStyleBackColor = true;
            btnRunAsync.Click += btnRunAsync_Click;
            // 
            // txtResults
            // 
            txtResults.AutoSize = true;
            txtResults.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtResults.Location = new Point(362, 257);
            txtResults.Name = "txtResults";
            txtResults.Size = new Size(68, 28);
            txtResults.TabIndex = 2;
            txtResults.Text = "results";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtResults);
            Controls.Add(btnRunAsync);
            Controls.Add(btnRunSync);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRunSync;
        private Button btnRunAsync;
        private Label txtResults;
    }
}
