namespace BTH3_CaoTuanKiet_24520894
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
            this.lbFormEventsInfo = new System.Windows.Forms.ListBox();
            this.bLoadNewForm = new System.Windows.Forms.Button();
            this.bExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbFormEventsInfo
            // 
            this.lbFormEventsInfo.FormattingEnabled = true;
            this.lbFormEventsInfo.Location = new System.Drawing.Point(34, 33);
            this.lbFormEventsInfo.Name = "lbFormEventsInfo";
            this.lbFormEventsInfo.Size = new System.Drawing.Size(503, 368);
            this.lbFormEventsInfo.TabIndex = 0;
            // 
            // bLoadNewForm
            // 
            this.bLoadNewForm.Location = new System.Drawing.Point(588, 33);
            this.bLoadNewForm.Name = "bLoadNewForm";
            this.bLoadNewForm.Size = new System.Drawing.Size(136, 56);
            this.bLoadNewForm.TabIndex = 1;
            this.bLoadNewForm.Text = "Load new form";
            this.bLoadNewForm.UseVisualStyleBackColor = true;
            // 
            // bExit
            // 
            this.bExit.Location = new System.Drawing.Point(590, 138);
            this.bExit.Name = "bExit";
            this.bExit.Size = new System.Drawing.Size(136, 56);
            this.bExit.TabIndex = 2;
            this.bExit.Text = "Exit";
            this.bExit.UseVisualStyleBackColor = true;
            // 
            // FormLifeCycleDisplayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(768, 435);
            this.Controls.Add(this.bExit);
            this.Controls.Add(this.bLoadNewForm);
            this.Controls.Add(this.lbFormEventsInfo);
            this.Name = "FormLifeCycleDisplayer";
            this.Text = "Form Life Cycle Displayer";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lbFormEventsInfo;
        private System.Windows.Forms.Button bLoadNewForm;
        private System.Windows.Forms.Button bExit;
    }
}

