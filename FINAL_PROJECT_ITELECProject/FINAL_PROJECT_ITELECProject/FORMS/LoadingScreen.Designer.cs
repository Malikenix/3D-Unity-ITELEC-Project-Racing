namespace FINAL_PROJECT_Gonato_Buenbrazo
{
    partial class LoadingScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoadingScreen));
            this.progBarLoading = new System.Windows.Forms.ProgressBar();
            this.loadingTime1 = new System.Windows.Forms.Timer(this.components);
            this.lblPercentLoad = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // progBarLoading
            // 
            this.progBarLoading.BackColor = System.Drawing.SystemColors.WindowText;
            this.progBarLoading.ForeColor = System.Drawing.Color.Black;
            this.progBarLoading.Location = new System.Drawing.Point(39, 429);
            this.progBarLoading.MarqueeAnimationSpeed = 10;
            this.progBarLoading.Name = "progBarLoading";
            this.progBarLoading.Size = new System.Drawing.Size(272, 23);
            this.progBarLoading.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progBarLoading.TabIndex = 1;
            // 
            // loadingTime1
            // 
            this.loadingTime1.Tick += new System.EventHandler(this.loadingTime1_Tick);
            // 
            // lblPercentLoad
            // 
            this.lblPercentLoad.AutoSize = true;
            this.lblPercentLoad.BackColor = System.Drawing.Color.Transparent;
            this.lblPercentLoad.Font = new System.Drawing.Font("Retro Gaming", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentLoad.ForeColor = System.Drawing.Color.AntiqueWhite;
            this.lblPercentLoad.Location = new System.Drawing.Point(601, 425);
            this.lblPercentLoad.Name = "lblPercentLoad";
            this.lblPercentLoad.Size = new System.Drawing.Size(55, 27);
            this.lblPercentLoad.TabIndex = 3;
            this.lblPercentLoad.Text = "100";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Retro Gaming", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.AntiqueWhite;
            this.label1.Location = new System.Drawing.Point(54, 385);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 37);
            this.label1.TabIndex = 4;
            this.label1.Text = "L O A D I N G\r\n";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LoadingScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImage = global::FINAL_PROJECT_Gonato_Buenbrazo.Properties.Resources.cropped2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(684, 474);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblPercentLoad);
            this.Controls.Add(this.progBarLoading);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LoadingScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "R O A D  R U S H";
            this.TransparencyKey = System.Drawing.Color.Transparent;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer loadingTime1;
        private System.Windows.Forms.Label lblPercentLoad;
        private System.Windows.Forms.ProgressBar progBarLoading;
        private System.Windows.Forms.Label label1;
    }
}

