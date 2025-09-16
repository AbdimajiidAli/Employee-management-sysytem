namespace Employee_management_sysytem
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.crp = new CircularProgressBar.CircularProgressBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // crp
            // 
            this.crp.AnimationFunction = WinFormAnimation.KnownAnimationFunctions.Liner;
            this.crp.AnimationSpeed = 500;
            this.crp.BackColor = System.Drawing.Color.Transparent;
            this.crp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crp.ForeColor = System.Drawing.Color.Aqua;
            this.crp.InnerColor = System.Drawing.Color.White;
            this.crp.InnerMargin = 2;
            this.crp.InnerWidth = -1;
            this.crp.Location = new System.Drawing.Point(94, 42);
            this.crp.MarqueeAnimationSpeed = 2000;
            this.crp.Name = "crp";
            this.crp.OuterColor = System.Drawing.Color.DarkOrange;
            this.crp.OuterMargin = -25;
            this.crp.OuterWidth = 26;
            this.crp.ProgressColor = System.Drawing.Color.Navy;
            this.crp.ProgressWidth = 25;
            this.crp.SecondaryFont = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crp.Size = new System.Drawing.Size(286, 309);
            this.crp.StartAngle = 270;
            this.crp.SubscriptColor = System.Drawing.Color.Red;
            this.crp.SubscriptMargin = new System.Windows.Forms.Padding(10, -35, 0, 0);
            this.crp.SubscriptText = "";
            this.crp.SuperscriptColor = System.Drawing.Color.Red;
            this.crp.SuperscriptMargin = new System.Windows.Forms.Padding(10, 35, 0, 0);
            this.crp.SuperscriptText = "";
            this.crp.TabIndex = 0;
            this.crp.TextMargin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.crp.Value = 68;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 398);
            this.Controls.Add(this.crp);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private CircularProgressBar.CircularProgressBar crp;
        private System.Windows.Forms.Timer timer1;
    }
}

