namespace Bai01
{
    partial class FormLifeCycleDisplayer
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
            this.lbEventDisplayer = new System.Windows.Forms.ListBox();
            this.bNewMessageBox = new System.Windows.Forms.Button();
            this.bExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbEventDisplayer
            // 
            this.lbEventDisplayer.FormattingEnabled = true;
            this.lbEventDisplayer.Location = new System.Drawing.Point(37, 38);
            this.lbEventDisplayer.Name = "lbEventDisplayer";
            this.lbEventDisplayer.Size = new System.Drawing.Size(454, 303);
            this.lbEventDisplayer.TabIndex = 0;
            // 
            // bNewMessageBox
            // 
            this.bNewMessageBox.Location = new System.Drawing.Point(536, 38);
            this.bNewMessageBox.Name = "bNewMessageBox";
            this.bNewMessageBox.Size = new System.Drawing.Size(138, 56);
            this.bNewMessageBox.TabIndex = 1;
            this.bNewMessageBox.Text = "Tạo một message box";
            this.bNewMessageBox.UseVisualStyleBackColor = true;
            this.bNewMessageBox.Click += new System.EventHandler(this.bNewMessageBox_Click);
            // 
            // bExit
            // 
            this.bExit.Location = new System.Drawing.Point(536, 121);
            this.bExit.Name = "bExit";
            this.bExit.Size = new System.Drawing.Size(138, 56);
            this.bExit.TabIndex = 2;
            this.bExit.Text = "Thoát";
            this.bExit.UseVisualStyleBackColor = true;
            this.bExit.Click += new System.EventHandler(this.bExit_Click);
            // 
            // FormLifeCycleDisplayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(708, 385);
            this.Controls.Add(this.bExit);
            this.Controls.Add(this.bNewMessageBox);
            this.Controls.Add(this.lbEventDisplayer);
            this.Name = "FormLifeCycleDisplayer";
            this.Text = "Form Life Cycle Displayer";
            this.Activated += new System.EventHandler(this.FormLifeCycleDisplayer_Activated);
            this.Deactivate += new System.EventHandler(this.FormLifeCycleDisplayer_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormLifeCycleDisplayer_FormClosing);
            this.Load += new System.EventHandler(this.FormLifeCycleDisplayer_Load);
            this.Click += new System.EventHandler(this.FormLifeCycleDisplayer_Click);
            this.Move += new System.EventHandler(this.FormLifeCycleDisplayer_Move);
            this.Resize += new System.EventHandler(this.FormLifeCycleDisplayer_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lbEventDisplayer;
        private System.Windows.Forms.Button bNewMessageBox;
        private System.Windows.Forms.Button bExit;
    }
}

