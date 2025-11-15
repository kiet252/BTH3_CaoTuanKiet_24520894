namespace Bai02
{
    partial class FormPaintEvent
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
            this.button1 = new System.Windows.Forms.Button();
            this.lblPaintEvent = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(289, 33);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(171, 82);
            this.button1.TabIndex = 0;
            this.button1.Text = "Thực hiện sự kiện Paint() của form";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblPaintEvent
            // 
            this.lblPaintEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaintEvent.Location = new System.Drawing.Point(303, 231);
            this.lblPaintEvent.Name = "lblPaintEvent";
            this.lblPaintEvent.Size = new System.Drawing.Size(145, 40);
            this.lblPaintEvent.TabIndex = 1;
            this.lblPaintEvent.Text = "Paint Event";
            this.lblPaintEvent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormPaintEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 450);
            this.Controls.Add(this.lblPaintEvent);
            this.Controls.Add(this.button1);
            this.Name = "FormPaintEvent";
            this.Text = "Form Paint Event";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblPaintEvent;
    }
}

